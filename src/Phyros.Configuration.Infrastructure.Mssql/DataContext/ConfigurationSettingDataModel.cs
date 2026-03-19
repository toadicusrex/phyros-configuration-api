namespace Phyros.Configuration.Infrastructure.Mssql.DataContext;

public class ConfigurationSettingDataModel
{
	public int ConfigurationSettingId { get; set; }
	public string OrganizationalUnit { get; set; }
	public string Key { get; set; }
	public string Value { get; set; }
	public string ValueType { get; set; }
	public bool Locked { get; set; }
}
