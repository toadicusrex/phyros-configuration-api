using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Phyros.Tenancy.Infrastructure.Mssql.DataContext;

[Table("Tenant")]
[Index(nameof(PhyrosClientDataModel.OrganizationalUnit),IsUnique = true, Name= "IX_Tenant_TenantName")]
public class PhyrosClientDataModel
{
	[Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
	public int TenantId { get; set; }

	[Column("TenantName"), StringLength(150)]
	public string OrganizationalUnit { get; set; }

	[StringLength(150)]
	public string HostName { get; set; }

	[StringLength(150)]
	public string? Title { get; set; }

	[StringLength(150)]
	public string? Theme { get; set; }

	[Column("DatabaseSever"), StringLength(150)]
	public string DatabaseServer { get; set; }

	[ StringLength(150)]
	public string? DatabaseName { get; set; }

	[StringLength(150)]
	public string? DatabaseUsername { get; set; }

	[StringLength(150)]
	public string DatabasePassword { get; set; }

	public DateTime? ValidUpTo { get; set; }

	public bool IsActive { get; set; }

	[StringLength(150)]
	public string? IntegrationToken { get; set; }


	public int? TenantGatewayTokenId { get; set; }
	public int NumRequestProcessors { get; set; }
	[StringLength(1000)]
	public string? ServiceBusConnection { get; set; }
	public int ServiceBusId { get; set; }
	public int? EnvironmentId { get; set; }
	public int? WebServerId { get; set; }
	public int SubscriptionId { get; set; }
	[StringLength(20)]
	public string? DbVersionNumber { get; set; }
	public DateTime? DbInstallDate { get; set; }
	[StringLength(20)]
	public string? CodeVersionNumber { get; set; }
	public DateTime? CodeInstallDate { get; set; }
	[StringLength(20)]
	public string? ReportVersionNumber { get; set; }
	public DateTime? ReportInstallDate { get; set; }
	[StringLength(24)]
	public string? StorageAccountName { get; set; }
	public DateTime? ArchiveDateTime { get; set; }
	[StringLength(1000)]
	public string? Industry { get; set; }
	[StringLength(50)]
	public string? WebServer { get; set; }

	[DefaultValue(false)]
	public bool HideFromDeploymentServices { get; set; }

	[ForeignKey("ServiceBusId")]	
	public ServiceBusDataModel HardwareServiceBus { get; set; }
}
