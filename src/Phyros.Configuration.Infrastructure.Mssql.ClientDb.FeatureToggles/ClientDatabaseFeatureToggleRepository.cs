using Phyros.Configuration.Infrastructure.Mssql.ClientDb.FeatureToggles.DataContext;
using Phyros.Logging;
using Phyros.Logging.Models;
using Phyros.OrganizationalUnits;
using Microsoft.EntityFrameworkCore;

namespace Phyros.Configuration.Infrastructure.Mssql.ClientDb.FeatureToggles;

public class ClientDatabaseFeatureToggleRepository : IClientDatabaseFeatureToggleRepository
{
	private readonly ClientDbFeatureToggleDataContextFactory _contextFactory;
	private readonly ILogWriter _logWriter;

	public ClientDatabaseFeatureToggleRepository(ClientDbFeatureToggleDataContextFactory contextFactory, ILogWriter logWriter)
	{
		_contextFactory = contextFactory;
		_logWriter = logWriter;
	}
	public async Task<IEnumerable<ClientFeatureToggle>> ReadAllFeatureToggles(OrganizationalUnit organizationalUnit)
	{
		await using var context = await _contextFactory(organizationalUnit);
		if (context != null)
		{
			var toggles = await context.FeatureToggles
				.Select(x => new ClientFeatureToggle() { Enabled = x.IsEnabled, FeatureName = x.FeatureName })
				.ToListAsync();
			return toggles;
		}

		return new ClientFeatureToggle[] { };
	}

	public async Task SetFeatureToggle(OrganizationalUnit organizationalUnit, ClientFeatureToggle featureToggle)
	{
		await using var context = await _contextFactory(organizationalUnit);
		if (context != null)
		{
			try
			{

				var toggleDataModel = await context.FeatureToggles
					.SingleOrDefaultAsync(x => x.FeatureName == featureToggle.FeatureName);
				if (toggleDataModel == null)
				{
					toggleDataModel = new ClientDbFeatureToggleDataModel();
					context.FeatureToggles.Add(toggleDataModel);
				}

				toggleDataModel.FeatureName = featureToggle.FeatureName;
				toggleDataModel.IsEnabled = featureToggle.Enabled;
				await context.SaveChangesAsync();
			}
			catch (Exception ex)
			{
				_logWriter.Log(LogEntry.Error(
					"Failed to update feature toggle '{toggleName}' in client database '{organizationalUnit}' due to unhandled exception.",
					ex, featureToggle.FeatureName, organizationalUnit));
			}
		}
	}
}
