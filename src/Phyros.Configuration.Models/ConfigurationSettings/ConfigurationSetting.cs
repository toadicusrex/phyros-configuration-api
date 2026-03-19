using Phyros.OrganizationalUnits;

namespace Phyros.Configuration.Models.ConfigurationSettings;

public class ConfigurationSetting
{
	public OrganizationalUnit OrganizationalUnit { get; set; } = String.Empty;
	public string Key { get; set; } = null!;
	public string? Value { get; set; }
	public string? ValueType { get; set; }
	public bool Locked { get; set; }
}
