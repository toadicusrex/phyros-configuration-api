namespace Phyros.Configuration.Api.Dtos.FeatureToggles;

public class FeatureToggleTreeNodeDto
{
	public Dictionary<string, FeatureToggleTreeNodeDto>? Nodes { get; set; }
	public Dictionary<string, FeatureToggleWithOrganizationalUnitDto>? Toggles { get; set; }
}
