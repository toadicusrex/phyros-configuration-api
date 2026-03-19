using Phyros.OrganizationalUnits;

namespace Phyros.Deployments.Models;

public record DeploymentAdvice
{
	public CurrentDeployment? CurrentDeployment { get; init; }
	public string? DeploymentGroup { get; init; }
	public OrganizationalUnit OrganizationalUnit { get; init; }
	public HostName[] HostNames { get; init; }
	public bool IsActive { get; init; }
	public VersionChangeKind ChangeKind { get; set; }
}
