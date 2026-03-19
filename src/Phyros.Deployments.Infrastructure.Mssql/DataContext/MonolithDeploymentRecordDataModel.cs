namespace Phyros.Deployments.Infrastructure.Mssql.DataContext;

public class MonolithDeploymentRecordDataModel
{
	public int MonolithDeploymentRecordId { get; set; }
	public string OrganizationalUnit { get; set; }
	public string Version { get; set; }
	public DateTime TimeStampUtc { get; set; }
}
