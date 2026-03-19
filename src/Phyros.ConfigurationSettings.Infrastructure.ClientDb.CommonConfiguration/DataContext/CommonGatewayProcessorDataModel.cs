using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Phyros.ConfigurationSettings.Infrastructure.ClientDb.CommonConfiguration.DataContext;

/// Module         :    NsEntity.Common
/// Author         :    SOMENDRA KUMAR TIWARI
/// Created Date   :    08/12/2016
/// Purpose        :    This class is used for Common GatewayProcessor table.
/// </summary>
[Table("Common_GatewayProcessor")]
public class CommonGatewayProcessorDataModel
{

	/// <summary>
	/// Gets or sets the gateway processor identifier.
	/// </summary>
	/// <value>
	/// The gateway processor identifier.
	/// </value>
	[Key]
	public int GatewayProcessorId { get; set; }

	/// <summary>
	/// Gets or sets the gateway processor.
	/// </summary>
	/// <value>
	/// The gateway processor.
	/// </value>
	public string GatewayProcessor { get; set; }
}
