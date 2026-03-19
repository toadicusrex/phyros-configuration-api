using Phyros.Configuration.Infrastructure.Mssql.FeatureToggleDataStore.DataContext;
using Phyros.FeatureToggles.Infrastructure;
using Phyros.FeatureToggles.Models;
using Phyros.OrganizationalUnits;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Logging.Abstractions;

namespace Phyros.Configuration.Infrastructure.Mssql.FeatureToggleDataStore;

public class FeatureToggleRepository : IFeatureToggleRepository
{
	private readonly IDbContextFactory<FeatureToggleDataContext> _contextFactory;
	private readonly IMapper _mapper;

	public FeatureToggleRepository(IDbContextFactory<FeatureToggleDataContext> contextFactory, IMapper mapper)
	{
		_contextFactory = contextFactory;
		_mapper = mapper;
	}
	public async Task<FeatureToggle?> Read(OrganizationalUnit organizationalUnit, string featureName)
	{
		await using var context = await _contextFactory.CreateDbContextAsync();
		var fullyQualifiedOrganizationalUnitNodes = organizationalUnit.GetFullyQualifiedNodes();
		var data = await context.FeatureToggles
			.Where(x => x.Name == featureName && fullyQualifiedOrganizationalUnitNodes.Contains(x.OrganizationalUnit))
			.AsNoTracking()
			.OrderByDescending(x => x.OrganizationalUnit.Length).ToListAsync();
		if (data.Any(x => x.Locked))
		{
			var lastLocked = data.Last(x => x.Locked);
			return new FeatureToggle(lastLocked.Name, lastLocked.OrganizationalUnit, new SimpleFeatureToggleValueRule(lastLocked.Enabled), lastLocked.Locked);
		}
		if (data.Count == 0)
		{
			return null;
		}

		var mostSpecific = data.First();
		return new FeatureToggle(mostSpecific.Name, mostSpecific.OrganizationalUnit, new SimpleFeatureToggleValueRule(mostSpecific.Enabled), mostSpecific.Locked);
	}

	public async Task Write(FeatureToggle toggle)
	{
		await using var context = await _contextFactory.CreateDbContextAsync();
		var dataModel = await context.FeatureToggles.SingleOrDefaultAsync(x => x.OrganizationalUnit == toggle.OrganizationalUnit && x.Name == toggle.FeatureName);
		if (dataModel == null)
		{
			dataModel = new FeatureToggleDataModel() { Name = toggle.FeatureName, OrganizationalUnit = toggle.OrganizationalUnit, };
			context.FeatureToggles.Add(dataModel);
		}
		// we only support the simple value rule right now
		dataModel.Enabled = ((SimpleFeatureToggleValueRule)toggle.ValueRule).Enabled;
		dataModel.Locked = toggle.Locked;
		await context.SaveChangesAsync();
	}

	public async Task<bool> RemoveFeatureToggle(OrganizationalUnit organizationalUnit, string featureName)
	{
		await using var context = await _contextFactory.CreateDbContextAsync();
		var dataModel = await context.FeatureToggles.SingleOrDefaultAsync(x => x.OrganizationalUnit == organizationalUnit && x.Name == featureName);
		if (dataModel == null)
		{
			return false;
		}
		context.FeatureToggles.Remove(dataModel);
		await context.SaveChangesAsync();
		return true;
	}

	public async Task<IEnumerable<FeatureToggle>> ReadAll(OrganizationalUnit pruneToOrganizationalUnit)
	{
		await using var context = await _contextFactory.CreateDbContextAsync();
		var fullyQualifiedOrganizationalUnitNodes = pruneToOrganizationalUnit.GetFullyQualifiedNodes();
		var dataModels = await context.FeatureToggles
			.Where(x => pruneToOrganizationalUnit == "" || fullyQualifiedOrganizationalUnitNodes.Contains(x.OrganizationalUnit) || x.OrganizationalUnit.StartsWith($"{pruneToOrganizationalUnit}."))
			.AsNoTracking()
			.OrderByDescending(x => x.OrganizationalUnit.Length).ToListAsync();
		return dataModels.Select(x => new FeatureToggle(x.Name, x.OrganizationalUnit, new SimpleFeatureToggleValueRule(x.Enabled), x.Locked));
	}
}
