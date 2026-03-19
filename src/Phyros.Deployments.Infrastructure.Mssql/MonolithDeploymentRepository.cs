using Phyros.Configuration.Utilities;
using Phyros.Deployments.Infrastructure.Mssql.DataContext;
using Phyros.Deployments.Models;
using Phyros.OrganizationalUnits;
using Phyros.Tenancy.Infrastructure;
using Phyros.Tenancy.Infrastructure.Mssql.DataContext;
using Microsoft.EntityFrameworkCore;
using Semver;

namespace Phyros.Deployments.Infrastructure.Mssql;

public class MonolithDeploymentRepository(TenancyDbContextFactory tenancyDbContextFactory,
	IDbContextFactory<DeploymentDbContext> configurationDbContextFactory)
	: IDeploymentRepository
{
	public async Task<MonolithInformation[]> GetByStatus(string status)
	{
		var isActive = false;
		if (string.CompareOrdinal(status, "active") == 0)
		{
			isActive = true;
		}
		else if (string.CompareOrdinal(status, "inactive") != 0)
		{
			throw new ArgumentException($"status not compatible: {status}.");
		}

		await using var tenancyDbContext = await tenancyDbContextFactory();
		var clientRecords = await tenancyDbContext.Clients.Where(x => x.IsActive == isActive && !x.HideFromDeploymentServices).ToListAsync();

		await using var configurationDbContext = await configurationDbContextFactory.CreateDbContextAsync();

		var deploymentRecords = await configurationDbContext.MonolithDeploymentRecords
			.GroupBy(x => x.OrganizationalUnit)
			.Select(t => new
			{
				t.Key,
				DeploymentRecord = t.OrderByDescending(x => x.TimeStampUtc).Select(x => new { x.TimeStampUtc, x.Version }).First(),
			}).ToListAsync();

		var deployments = clientRecords.Select(clientRecord =>
			{
				var deploymentRecord = deploymentRecords.SingleOrDefault(x => x.Key == clientRecord.OrganizationalUnit);
				return new MonolithInformation
				{
					OrganizationalUnit = clientRecord.OrganizationalUnit,
					HostNames = [new HostName() { Name = clientRecord.HostName.ToLower() }],
					IsActive = clientRecord.IsActive,
					CurrentDeployment = deploymentRecord != null
						? new CurrentDeployment
						{
							Version = deploymentRecord.DeploymentRecord.Version.GetSemanticVersion(),
							TimeStampUtc = deploymentRecord.DeploymentRecord.TimeStampUtc
						}
						: null
				};
			})
			.ToArray();
		return deployments;
	}

	public async Task<MonolithInformation> Get(string organizationalUnit)
	{
		await using var tenancyDbContext = await tenancyDbContextFactory();

		// the clientRecord may be null, in the case of a new tenant with no history. 
		var clientRecord = await tenancyDbContext.Clients.FirstOrDefaultAsync(x => x.OrganizationalUnit == organizationalUnit && !x.HideFromDeploymentServices);

		await using var configurationDbContext = await configurationDbContextFactory.CreateDbContextAsync();

		var deploymentRecord = await configurationDbContext.MonolithDeploymentRecords
			.OrderByDescending(x => x.TimeStampUtc)
			.FirstOrDefaultAsync(x => x.OrganizationalUnit == organizationalUnit);

		return deploymentRecord is not null ? new MonolithInformation
		{
			OrganizationalUnit = organizationalUnit,
			// if the clientRecord is null, create a "default" host name (currently "<organizationalunit>.Phyros.com").
			HostNames = [new HostName() { Name = clientRecord?.HostName.ToLower() ?? $"{organizationalUnit.ToLower()}.Phyros.com" }],
			IsActive = clientRecord?.IsActive ?? false,
			CurrentDeployment = new CurrentDeployment
			{
				TimeStampUtc = deploymentRecord!.TimeStampUtc,
				Version = deploymentRecord!.Version.GetSemanticVersion()
			}
		} : new MonolithInformation()
		{
			OrganizationalUnit = organizationalUnit,
			HostNames = [new HostName() { Name = clientRecord?.HostName.ToLower() ?? $"{organizationalUnit.ToLower()}.Phyros.com" }],
			IsActive = clientRecord?.IsActive ?? true,
		};
	}

	public async Task Update(OrganizationalUnit organizationalUnit, SemVersion version)
	{
		await using var configurationDbContext = await configurationDbContextFactory.CreateDbContextAsync();
		await configurationDbContext.MonolithDeploymentRecords.AddAsync(new MonolithDeploymentRecordDataModel
		{
			OrganizationalUnit = organizationalUnit,
			Version = version.ToString(),
			TimeStampUtc = DateTime.UtcNow
		});
		await configurationDbContext.SaveChangesAsync();
	}
}
