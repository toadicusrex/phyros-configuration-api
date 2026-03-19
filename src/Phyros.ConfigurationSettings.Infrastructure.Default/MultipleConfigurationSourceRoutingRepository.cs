using Phyros.Configuration.Models.ConfigurationSettings;
using Phyros.Configuration.Models.Exceptions;
using Phyros.OrganizationalUnits;

namespace Phyros.ConfigurationSettings.Infrastructure.Default;

public class MultipleConfigurationSourceRoutingRepository(IConfigurationLocator locator, ConfigurationSettingRepositoryFactory settingRepositoryFactory)
	: IConfigurationSettingRepository
{
	public async Task<ConfigurationSetting?> Read(OrganizationalUnit organizationalUnit, string key)
	{
		if (String.IsNullOrWhiteSpace(key))
		{
			throw new ArgumentNullException(nameof(key));
		}
		var configSource = await locator.GetConfigurationRepository(key);
		if (configSource == null)
		{
			throw new PhyrosConfigurationException($"Unable to find configured source for key '{key}'", key, organizationalUnit);
		}

		var repository = await settingRepositoryFactory(configSource);
		if (repository == null)
		{
			throw new PhyrosConfigurationException(
				$"Requested configuration key '{key}' is identified as being in source '{configSource}' but no source of that name is registered.",
				key, organizationalUnit);
		}

		return await repository.Read(organizationalUnit, key);
	}

	public async Task Write(ConfigurationSetting setting)
	{
		if (String.IsNullOrWhiteSpace(setting.Key))
		{
			throw new ArgumentNullException(nameof(setting.Key));
		}
		var configSource = await locator.GetConfigurationRepository(setting.Key);
		if (configSource == null)
		{
			throw new PhyrosConfigurationException($"Unable to find configured source for key '{setting.Key}'", setting.Key, setting.OrganizationalUnit);
		}

		var repository = await settingRepositoryFactory(configSource);
		if (repository == null)
		{
			throw new PhyrosConfigurationException(
				$"Requested configuration key '{setting.Key}' is identified as being in source '{configSource}' but no source of that name is registered.",
				setting.Key, setting.OrganizationalUnit);
		}

		await repository.Write(setting);
	}

	public async Task<bool> Remove(OrganizationalUnit organizationalUnit, string key)
	{
		if (String.IsNullOrWhiteSpace(key))
		{
			throw new ArgumentNullException(nameof(key));
		}
		var configSource = await locator.GetConfigurationRepository(key);
		if (configSource == null)
		{
			throw new PhyrosConfigurationException($"Unable to find configured source for key '{key}'", key, organizationalUnit);
		}

		var repository = await settingRepositoryFactory(configSource);
		return await repository.Remove(organizationalUnit, key);
	}

	public async Task<bool> CheckForKeyExistence(string key)
	{
		if (String.IsNullOrWhiteSpace(key))
		{
			throw new ArgumentNullException(nameof(key));
		}
		var configSource = await locator.GetConfigurationRepository(key);
		if (configSource == null)
		{
			throw new PhyrosConfigurationException($"Unable to find configured source for key '{key}'", key, "");
		}

		var repository = await settingRepositoryFactory(configSource);
		if (repository == null)
		{
			throw new PhyrosConfigurationException(
				$"Requested configuration key '{key}' is identified as being in source '{configSource}' but no source of that name is registered.",
				key, "");
		}
		return await repository.CheckForKeyExistence(key);
	}
}
