using Semver;

namespace Phyros.Deployments.Models;

public class CurrentDeployment
{
	public SemVersion Version { get; set; }
	public DateTime TimeStampUtc { get; set; }
}
