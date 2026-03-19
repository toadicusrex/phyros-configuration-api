using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Phyros.ConfigurationSettings.Infrastructure.ClientDb.CommonConfiguration.DataContext;

/// <summary>
/// Module         :    NsEntity
/// Author         :    Krishna Shankar
/// Created Date   :    08/08/2014
/// Purpose        :    This class is used for Common.Language table.
/// </summary>
[Table("Common_Language")]
public class CommonLanguageDataModel
{
	/// <summary>
	/// Gets or sets the language identifier.
	/// </summary>
	/// <value>
	/// The language identifier.
	/// </value>
	[Key]
	[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
	public int LangId { get; set; }

	/// <summary>
	/// Gets or sets the locale.
	/// </summary>
	/// <value>
	/// The language code.
	/// </value>
	[MaxLength(8)]
	[Required]
	public string Locale { get; set; }

	/// <summary>
	/// Gets or sets the resource name.
	/// </summary>
	/// <value>
	/// The resource name.
	/// </value>
	[MaxLength(22)]
	[Required]
	public string ResourceName { get; set; }

	/// <summary>
	/// Gets or sets the availability of the language.
	/// </summary>
	/// <value>
	/// The availability of the language.
	/// </value>
	[Required]
	public int Available { get; set; }
}
