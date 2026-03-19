using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Phyros.Configuration.Infrastructure;
using Phyros.Configuration.Models.ConfigurationSettings;
using Phyros.Configuration.Models.Exceptions;
using Phyros.ConfigurationEvents.Infrastructure;
using Phyros.ConfigurationSettings.Infrastructure;
using Phyros.OrganizationalUnits;
using Microsoft.EntityFrameworkCore.Design.Internal;

namespace Phyros.Configuration.Managers.Default;

public class ConfigurationSettingManager(IConfigurationSettingRepository settingRepository,
																				 IConfigurationSettingGroupRepository groupRepository,
																				 IDomainEventPublisher eventPublisher,
																				 IConfigurationSettingKeyRepository configurationSettingKeyRepository,
																				 IConfigurationMap configurationMap,
																				 ChainedConfigurationSettingContainer chainedConfigurationSettingContainer) : IConfigurationSettingManager
{
	private readonly ChainedConfigurationSettingContainer _chainedConfigurationSettingContainer = chainedConfigurationSettingContainer;
	private readonly IConfigurationSettingGroupRepository _groupRepository = groupRepository;
	private readonly IConfigurationMap _configurationMap = configurationMap;
	private readonly IConfigurationSettingRepository _settingRepository = settingRepository;


	public async Task PruneSettingGroup(string groupName, OrganizationalUnit requestingOrganizationalUnit, IEnumerable<ConfigurationSetting> foundConfigurationSettings)
	{
		var configurationSettings = foundConfigurationSettings.ToList();
		var keys = configurationSettings.Select(x =>
		{
			if (requestingOrganizationalUnit.Equals(x.OrganizationalUnit) ||
					requestingOrganizationalUnit.ToString().StartsWith(x.OrganizationalUnit.ToString()))
			{
				return x.Key;
			}
			return x.OrganizationalUnit.IsDescendantOf(requestingOrganizationalUnit)
				? $"{x.OrganizationalUnit}|{x.Key}"
				: String.Empty;
		}).Where(x => !String.IsNullOrEmpty(x)).ToList();
		await _groupRepository.SaveGroup(groupName, keys);
	}

	public Task<ConfigurationSetting?> GetValue(OrganizationalUnit requestingOrganizationalUnit, string key)
	{
		// the organizational unit parameter organizationalUnitString reflects the org unit requesting the setting.
		// the key may contain a pipe at the beginning that suggests an alternate key.
		var splitKey = key.Split('|');
		if (splitKey.Length == 1)
		{
			// if the splitKey == 1, we're going to retrieve the settings based on the requesting org unit because there is no
			// organizational unit embedded in the key.
			return _settingRepository.Read(requestingOrganizationalUnit, key);
		}
		else if (splitKey.Length == 2)
		{
			// if the splitKey == 2, the first value is an embedded organizational unit, and the second is the key name.
			var keyOrganizationalUnit = OrganizationalUnit.Parse(splitKey[0]);
			if (Equals(keyOrganizationalUnit, requestingOrganizationalUnit))
			{
				// if the requesting organizational unit matches the key-embedded organizational unit, just treat it as though there was no
				// org unit embedded in the key.
				return _settingRepository.Read(requestingOrganizationalUnit, splitKey[1]);
			}
			else if (keyOrganizationalUnit.IsDescendantOf(requestingOrganizationalUnit))
			{
				// if the embedded org unit is a descendant of the requesting org unit, we will use the embedded org unit.
				return _settingRepository.Read(keyOrganizationalUnit, splitKey[1]);
			}
			else
			{
				// since the embedded org unit is not a descendant of the requesting org unit, it shouldn't have access.
				return _settingRepository.Read(requestingOrganizationalUnit, splitKey[1]);
			}
		}

		throw new FormatException(ExceptionConstants.InvalidConfigurationKeyFormat);
	}

	public async Task<IEnumerable<ConfigurationSetting>> GetValues(OrganizationalUnit organizationalUnit, IEnumerable<string> keys)
	{
		// the keys might be composite, i.e. keys have a pipe value that denotes an organizational unit such as "familyfuncenter|keyname".  If so, change the organizational unit to the 
		// embedded org unit if the embedded org unit is a descendant of the parameter org unit (i.e. the Phyros node or a client "central" org unit ("familyfuncenter"), or something
		// like that).
		var raw = keys.Select(x =>
		{
			var split = x.Split('|');
			if (split.Length is 0 or > 2)
			{
				throw new FormatException(ExceptionConstants.InvalidConfigurationKeyFormat);
			}
			var keyOrganizationalUnit = organizationalUnit;
			if (split.Length == 2 && OrganizationalUnit.Parse(split[0]).IsDescendantOf(organizationalUnit))
			{
				keyOrganizationalUnit = split[0];
			}
			return new { OrganizationalUnit = keyOrganizationalUnit, KeyName = split.Length == 2 ? split[1] : split[0] };
		}).DistinctBy(x => $"{x.OrganizationalUnit}|{x.KeyName}")
			.ToList();
		var results = await Task.WhenAll(raw.Select(async x => (await GetValue(x.OrganizationalUnit, x.KeyName))
																																																							?? new ConfigurationSetting()
																																																							{
																																																								Key = x.KeyName,
																																																								Locked = false,
																																																								OrganizationalUnit = x.OrganizationalUnit,
																																																								ValueType = "No record found."
																																																							}));
		// this last distinct check is for the case that we may have retrieved the same setting for different requested values; for example,
		// if we have requested a setting for one organizational unit and then one of its children, but the child value has been deleted.
		// in this case, both the requested values would result in the parent value; we'll just delete the duplicate.
		return results.DistinctBy(x => $"{x.OrganizationalUnit}|{x.Key}"); 
	}

	public async Task<IEnumerable<ConfigurationSetting>> GetGroupValues(OrganizationalUnit organizationalUnit, string groupName)
	{
		var keyNames = await _groupRepository.GetSettingGroup(groupName);
		return await GetValues(organizationalUnit, keyNames.Distinct());
	}

	public Task<bool> CheckKeyExistence(string key)
	{
		var split = key.Split("|");
		return split.Length switch
		{
			1 => _settingRepository.CheckForKeyExistence(split[0]),
			2 => _settingRepository.CheckForKeyExistence(split[1]),
			_ => throw new FormatException(ExceptionConstants.InvalidConfigurationKeyFormat)
		};
	}

	public async Task<IEnumerable<string>> GetKnownKeys()
	{
		var keys = (await configurationSettingKeyRepository
									.GetAllKeys()) as List<string> ?? new List<string>(); // avoid allocating another List by not calling .ToList()
		var legacyKeys = _configurationMap.GetAllKeys();
		keys.AddRange(legacyKeys);
		return keys.Distinct().Order();
	}

	public async Task SetValue(ConfigurationSetting setting)
	{
		await _settingRepository.Write(setting);
		await eventPublisher.PublishConfigurationChangedEvent(setting.Key, setting.OrganizationalUnit);
		var chainedKeys = _chainedConfigurationSettingContainer.GetChainedConfigurationSettings(setting.Key).ToList();
		if (chainedKeys.Count > 0)
		{
			await Task.WhenAll(chainedKeys.Select(key => eventPublisher.PublishConfigurationChangedEvent(key, setting.OrganizationalUnit)));
		}
	}

	public async Task<bool> RemoveValue(OrganizationalUnit organizationalUnit, string key)
	{
		var removed = await _settingRepository.Remove(organizationalUnit, key);
		if (removed)
		{
			await eventPublisher.PublishConfigurationDeletedEvent(key, organizationalUnit);
		}
		return removed;
	}
}
