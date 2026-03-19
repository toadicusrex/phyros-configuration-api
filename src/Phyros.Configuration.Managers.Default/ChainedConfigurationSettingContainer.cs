using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Phyros.Configuration.Models.ConfigurationSettings;

namespace Phyros.Configuration.Managers.Default;
public class ChainedConfigurationSettingContainer
{
	private readonly Dictionary<string, List<string>> _chainedSettingKeys = new() { 
		{ ConfigurationKeys.LocalizationId, [ConfigurationKeys.Localization] },
		{ ConfigurationKeys.CultureId, [ConfigurationKeys.Culture] },
		{ ConfigurationKeys.GatewayProcessorId, [ConfigurationKeys.GatewayProcessor]}
	};
	public IEnumerable<string> GetChainedConfigurationSettings(string configurationSettingKey)
	{
		if (_chainedSettingKeys.TryGetValue(configurationSettingKey, out var chainSet))
		{
			return chainSet;
		}
		return Array.Empty<string>();
	}
}
