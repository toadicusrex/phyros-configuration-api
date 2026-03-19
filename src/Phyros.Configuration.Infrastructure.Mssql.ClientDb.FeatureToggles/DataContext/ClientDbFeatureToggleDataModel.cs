using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Phyros.Configuration.Infrastructure.Mssql.ClientDb.FeatureToggles.DataContext;

[Table("FeatureToggle")]
public class ClientDbFeatureToggleDataModel
{
	[Key] 
	[StringLength(100)] 
	public string FeatureName { get; set; } = string.Empty;

	[StringLength(1000)] 
	public bool IsEnabled { get; set; }
}
