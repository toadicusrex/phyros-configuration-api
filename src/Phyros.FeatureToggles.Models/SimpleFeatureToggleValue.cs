namespace Phyros.FeatureToggles.Models;
public class SimpleFeatureToggleValueRule : IFeatureToggleValueRule
{
	private const string ValueKind = "Simple";

	public SimpleFeatureToggleValueRule(bool enabled)
	{
		Enabled = enabled;
	}

	public new string Kind => ValueKind;

	public bool Enabled { get; set; }
}
