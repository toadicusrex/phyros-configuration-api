using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Phyros.OrganizationalUnits;

namespace Phyros.ConfigurationSettings.Infrastructure;
public interface IConfigurationSettingGroupRepository
{
	Task<IEnumerable<string>> GetSettingGroup(string groupName);
	Task<bool> RemoveSettingGroup(string groupName);
	Task SaveGroup(string groupName, List<string> keys);
}
