using System.ComponentModel;

namespace Phyros.Configuration.Api.Dtos.Configurations;

public class ConfigurationSettingWithKeyDto : ConfigurationSettingDto
{
	public string Key { get; set; } = String.Empty;
}
