using Phyros.FeatureToggles.Models;
using Phyros.OrganizationalUnits;

namespace Phyros.Configuration.Managers;
public interface IFeatureToggleManager
{
	Task<bool> RemoveFeatureToggle(OrganizationalUnit organizationalUnit, string featureName);
	Task<FeatureToggle> GetFeatureToggleValue(OrganizationalUnit organizationalUnit, string featureName);
	Task SetToggle(FeatureToggle changedToggle);
	Task<FeatureToggle?> GetValue(OrganizationalUnit organizationalUnit, string featureName);
	Task<IEnumerable<string>> MigrateClientFeatureToggles(string originalOrganizationalUnit, string targetOrganizationalUnit);
	Task<IEnumerable<string>> MigrateAllClientFeatureToggles();
	Task<FeatureToggleTreeNode> GetTree(OrganizationalUnit pruneToOrganizationalUnit);
}
