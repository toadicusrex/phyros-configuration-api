using Phyros.FeatureToggles.Models;
using Phyros.OrganizationalUnits;

namespace Phyros.FeatureToggles.Infrastructure;
public interface IFeatureToggleRepository
{
	Task<FeatureToggle?> Read(OrganizationalUnit organizationalUnit, string featureName);
	Task Write(FeatureToggle toggle);
	Task<bool> RemoveFeatureToggle(OrganizationalUnit organizationalUnit, string featureName);
	Task<IEnumerable<FeatureToggle>> ReadAll(OrganizationalUnit pruneToOrganizationalUnit);
}
