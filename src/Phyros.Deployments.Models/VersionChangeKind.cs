namespace Phyros.Deployments.Models;

public enum VersionChangeKind
{
	Major,
	Minor,
	Patch,
	HotFix,
	NoChange,
	Downgrade,
	NoDeploymentHistory
}
