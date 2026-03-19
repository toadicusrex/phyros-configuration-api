using Phyros.Configuration.Models.ConfigurationSettings;
using Phyros.OrganizationalUnits;

namespace Phyros.ConfigurationSettings.Infrastructure;

public interface IConfigurationSettingRepository
{
	Task Write(ConfigurationSetting configurationSetting);
	Task<ConfigurationSetting?> Read(OrganizationalUnit organizationalUnit, string key);
	Task<bool> Remove(OrganizationalUnit organizationalUnit, string key);
	Task<bool> CheckForKeyExistence(string key);
}
