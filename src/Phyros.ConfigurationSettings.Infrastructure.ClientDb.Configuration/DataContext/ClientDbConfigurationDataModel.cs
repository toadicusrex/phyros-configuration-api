using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Phyros.ConfigurationSettings.Infrastructure.ClientDb.Configuration.DataContext;

[Table("Configuration", Schema = "dbo")]
public class ClientDbConfigurationDataModel
{
	[Key] 
	[StringLength(100)] 
	public string Key { get; set; } = string.Empty;

	[StringLength(1000)] 
	public string Value { get; set; } = string.Empty;
}
