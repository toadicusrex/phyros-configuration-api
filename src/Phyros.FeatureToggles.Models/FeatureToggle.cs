using Phyros.OrganizationalUnits;
using Ardalis.GuardClauses;

namespace Phyros.FeatureToggles.Models;
public class FeatureToggle
{
	public FeatureToggle(string featureName, OrganizationalUnit organizationalUnit, IFeatureToggleValueRule valueRule, bool locked)
	{
		SetFeatureName(featureName);
		SetOrganizationalUnit(organizationalUnit);
		ValueRule = Guard.Against.Null(valueRule);
		Locked = locked;
	}

	public OrganizationalUnit OrganizationalUnit { get; private set; }
	public string FeatureName { get; private set; }
	public bool Locked { get; private set; }
	public IFeatureToggleValueRule ValueRule { get; }

	public void SetOrganizationalUnit(OrganizationalUnit organizationalUnit)
	{
		OrganizationalUnit = organizationalUnit ?? String.Empty;
	}

	public void SetFeatureName(string featureName)
	{
		FeatureName = Guard.Against.NullOrWhiteSpace(featureName);
	}
}
