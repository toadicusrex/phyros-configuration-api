using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Phyros.OrganizationalUnits;

namespace Phyros.Configuration.Managers;
public interface IConfigurationSettingGroupManager
{
	Task<IEnumerable<string>> GetSettingGroup(string groupName);
	Task<bool> RemoveSettingGroup(string groupName);
	Task EnsureSettingGroupContainsKey(OrganizationalUnit requestingOrganizationalUnit, string groupName, string key);
	Task SaveSettingGroup(string groupName, List<string> keys);
}
