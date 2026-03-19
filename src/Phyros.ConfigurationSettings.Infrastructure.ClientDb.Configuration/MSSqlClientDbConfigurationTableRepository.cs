using Phyros.Configuration.Models.ConfigurationSettings;
using Phyros.Configuration.Models.Exceptions;
using Phyros.ConfigurationSettings.Infrastructure.ClientDb.Configuration.DataContext;
using Phyros.OrganizationalUnits;
using Microsoft.EntityFrameworkCore;

namespace Phyros.ConfigurationSettings.Infrastructure.ClientDb.Configuration;

public class MsSqlClientDbConfigurationTableRepository(ClientDbConfigurationDataContextFactory dataContextFactory)
	: IConfigurationSettingRepository
{
	public async Task<ConfigurationSetting?> Read(OrganizationalUnit organizationalUnit, string key)
	{

		if (String.IsNullOrWhiteSpace(key))
		{
			throw new ArgumentNullException(nameof(key), $"Parameter {key} cannot be null, empty, or whitespace.");
		}

		return await RetrieveFromDatabase(organizationalUnit, key);
	}

	public async Task Write(ConfigurationSetting setting)
	{
		if (setting == null)
		{
			throw new ArgumentNullException(nameof(setting));
		}

		await using var context = await dataContextFactory(setting.OrganizationalUnit);
		if (context != null)
		{
			var dataModel = await context.ConfigurationValues.SingleOrDefaultAsync(x => x.Key == setting.Key);
			if (dataModel == null)
			{
				await context.ConfigurationValues.AddAsync(
					new ClientDbConfigurationDataModel() { Key = setting.Key, Value = setting.Value! });
			}
			else
			{
				dataModel.Value = setting.Value;
			}

			await context.SaveChangesAsync();
		}
	}


	private async Task<ConfigurationSetting?> RetrieveFromDatabase(OrganizationalUnit organizationalUnit, string key)
	{
		await using var context = await dataContextFactory(organizationalUnit);
		if (context != null)
		{
			var dataModel = await context.ConfigurationValues.SingleOrDefaultAsync(x => x.Key == key);
			if (dataModel == null)
			{
				throw new PhyrosConfigurationException(
					$"Unable to locate a configuration record in the 'Configuration' table for key '{key}'.", key,
					organizationalUnit);
			}

			return new ConfigurationSetting()
			{
				Key = key,
				ValueType = "string",
				OrganizationalUnit = organizationalUnit,
				Locked = true,
				Value = dataModel.Value
			};
		}
		return default;
}

	public Task<bool> Remove(OrganizationalUnit organizationalUnit, string key)
	{
		throw new PhyrosConfigurationException("Unable to remove values from the client database's Configuration table at present.  Removing these values may cause programmatic errors.", key, organizationalUnit);
	}

	public Task<bool> CheckForKeyExistence(string key)
	{
		// we can actually check for the key, but that can be a future enhancement.  For now, we really don't care - if the map says a key is in this table, we will just use that
		// as the source of truth.  This call is used when trying to add a configuration setting key to a configuration group... and if it's mapped, it likely exists.
		return Task.FromResult(true);
	}
}
