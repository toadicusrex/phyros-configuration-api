using Phyros.Deployments.Models;
using Phyros.OrganizationalUnits;
using Semver;

namespace Phyros.Deployments.Infrastructure;

public interface IDeploymentRepository
{
	Task<MonolithInformation[]> GetByStatus(string status);
	Task<MonolithInformation> Get(string organizationalUnit);
	Task Update(OrganizationalUnit organizationalUnit, SemVersion version);
}
