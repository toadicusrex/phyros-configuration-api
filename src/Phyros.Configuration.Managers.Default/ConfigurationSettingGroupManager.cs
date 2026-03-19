using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Phyros.Configuration.Models.Exceptions;
using Phyros.ConfigurationSettings.Infrastructure;
using Phyros.OrganizationalUnits;

namespace Phyros.Configuration.Managers.Default;
public class ConfigurationSettingGroupManager(IConfigurationSettingRepository settingRepository, IConfigurationSettingGroupRepository groupRepository) : IConfigurationSettingGroupManager
{
	private readonly IConfigurationSettingGroupRepository _groupRepository = groupRepository;
	private readonly IConfigurationSettingRepository _settingRepository = settingRepository;

	public Task<IEnumerable<string>> GetSettingGroup(string groupName)
	{
		return _groupRepository.GetSettingGroup(groupName);
	}

	public Task<bool> RemoveSettingGroup(string groupName)
	{
		return _groupRepository.RemoveSettingGroup(groupName);
	}

	public async Task EnsureSettingGroupContainsKey(OrganizationalUnit requestingOrganizationalUnit, string groupName, string key)
	{
		var keys = (await _groupRepository.GetSettingGroup(groupName) ?? []).ToList();
		var splitKey = key.Split('|');
		string keyName;
		switch (splitKey.Length)
		{
			case 1:
				keyName = splitKey[0];
				break;
			case 2:
				{
					var embeddedOrganizationalUnit = OrganizationalUnit.Parse(splitKey[0]);
					if (embeddedOrganizationalUnit.IsDescendantOf(requestingOrganizationalUnit))
					{
						// if the target is a descendant, add it as a descendant
						keyName = requestingOrganizationalUnit.Equals(embeddedOrganizationalUnit) ? splitKey[1] : key;
					}
					else
					{
						// otherwise... add it as a current node entry (no org unit)
						keyName = splitKey[1];
					}
					break;
				}
			default:
				throw new FormatException(ExceptionConstants.InvalidConfigurationKeyFormat);
		}
		if (!keys.Contains(keyName))
		{
			keys.Add(keyName);
		}
		await _groupRepository.SaveGroup(groupName, keys);
	}

	public async Task SaveSettingGroup(string groupName, List<string> keys)
	{
		await _groupRepository.SaveGroup(groupName, keys);
	}
}
