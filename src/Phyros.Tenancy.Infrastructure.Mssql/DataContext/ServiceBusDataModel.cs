using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Phyros.Tenancy.Infrastructure.Mssql.DataContext;

[Table("ServiceBus")]
public class ServiceBusDataModel
{
	[Key]
	[Column("ServiceBusId")]
	public int ServiceBusId { get; set; }

	[Column("Name")]
	public string ServiceBusName { get; set; }
	public string PrimaryKey { get; set; } = null!;
	public string PrimaryConnectionString { get; set; } = null!;
}
