using Phyros.Configuration.Models.ConfigurationSettings;
using Phyros.OrganizationalUnits;

namespace Phyros.Configuration.Managers;

public interface IConfigurationSettingManager
{
	Task SetValue(ConfigurationSetting setting);
	Task<bool> RemoveValue(OrganizationalUnit organizationalUnit, string key);
	Task PruneSettingGroup(string groupName, OrganizationalUnit requestingOrganizationalUnit, IEnumerable<ConfigurationSetting> foundConfigurationSettings);
	Task<ConfigurationSetting> GetValue(OrganizationalUnit requestingOrganizationalUnit, string key);
	Task<IEnumerable<ConfigurationSetting>> GetValues(OrganizationalUnit organizationalUnit, IEnumerable<string> keys);
	Task<IEnumerable<ConfigurationSetting>> GetGroupValues(OrganizationalUnit organizationalUnit, string groupName);
	Task<bool> CheckKeyExistence(string key);
	Task<IEnumerable<string>> GetKnownKeys();
}

