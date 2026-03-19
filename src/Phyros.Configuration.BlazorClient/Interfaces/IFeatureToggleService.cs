using Phyros.Configuration.BlazorClient.Models;

namespace Phyros.Configuration.BlazorClient.Interfaces;

public interface IFeatureToggleService
{
	Task<FeatureToggleTreeNodeDto> GetFeatureToggleTree(string orgUnit);
	Task AddNewFeatureToggle(NewFeatureToggleDto newFeatureToggle);
	Task UpdateToggle(string toggleKey, FeatureToggleWithOrganizationalUnitDto toggle);
	string FormatOU(string OU);
}
