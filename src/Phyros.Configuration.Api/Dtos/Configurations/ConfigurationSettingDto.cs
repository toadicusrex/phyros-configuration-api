using System.ComponentModel;

namespace Phyros.Configuration.Api.Dtos.Configurations;

public class ConfigurationSettingDto
{
	public string? Value { get; set; }
	public string? ValueType { get; set; }
	[DefaultValue(false)]
	public bool Locked { get; set; } = false;
}
