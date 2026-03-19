using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Phyros.Configuration.Infrastructure.Mssql.FeatureToggleDataStore.DataContext;

[Index(nameof(Name), nameof(OrganizationalUnit), IsUnique = true)]
public class FeatureToggleDataModel
{
	[Key]
	[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
	public int FeatureToggleId { get; set; }

	[StringLength(100)]
	public string Name { get; set; } = null!;

	[StringLength(500)]
	public string OrganizationalUnit { get; set; } = null!;

	public bool Enabled { get; set; }

	public bool Locked { get; set; }

}
