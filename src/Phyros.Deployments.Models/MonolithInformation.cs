using Phyros.OrganizationalUnits;

namespace Phyros.Deployments.Models;

public class MonolithInformation
{
	public OrganizationalUnit OrganizationalUnit { get; set; }
	public HostName[] HostNames { get; set; }
	public CurrentDeployment? CurrentDeployment { get; set; }
	public bool IsActive { get; set; }
}
