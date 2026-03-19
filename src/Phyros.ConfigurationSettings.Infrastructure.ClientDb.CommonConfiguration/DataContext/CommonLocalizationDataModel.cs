using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Phyros.ConfigurationSettings.Infrastructure.ClientDb.CommonConfiguration.DataContext;

/// <summary>
/// Module         :    NsEntity
/// Author         :    Shiv singh
/// Created Date   :    02/17/2017
/// Purpose        :    This class is used for Common_Localization table.
/// </summary>
[Table("Common_Localization")]
public class CommonLocalizationDataModel
{
	/// <summary>
	/// Gets or sets the localize identifier.
	/// </summary>
	/// <value>
	/// The localize identifier.
	/// </value>
	[Key]
	[Column(Order = 1)]
	[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
	public int LocalizeId { get; set; }

	/// <summary>
	/// Gets or sets the localize code.
	/// </summary>
	/// <value>
	/// The localize code.
	/// </value>
	[Column(Order = 2, TypeName = "VARCHAR")]
	[MaxLength(8)]
	[Required]
	public string LocalizeCode { get; set; }

	/// <summary>
	/// Gets or sets the name of the localize.
	/// </summary>
	/// <value>
	/// The name of the localize.
	/// </value>
	[Column(Order = 3, TypeName = "NVARCHAR")]
	[MaxLength(22)]
	[Required]
	public string LocalizeName { get; set; }

	/// <summary>
	/// Gets or sets the available.
	/// </summary>
	/// <value>
	/// The available.
	/// </value>
	[Column(Order = 4)]
	[Required]
	public int Available { get; set; }

}
