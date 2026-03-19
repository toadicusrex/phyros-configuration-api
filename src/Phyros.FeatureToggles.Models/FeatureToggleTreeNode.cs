using Ardalis.GuardClauses;

namespace Phyros.FeatureToggles.Models;
public class FeatureToggleTreeNode
{
	private Dictionary<string, FeatureToggleTreeNode>? _nodes { get; set; } = null;

	public IEnumerable<KeyValuePair<string, FeatureToggleTreeNode>> Nodes => _nodes.AsEnumerable(); 
	public FeatureToggleTreeNode? this[string featureName]
	{
		get
		{
			return _nodes?.GetValueOrDefault(featureName);
		}
		set
		{
			if (value != null)
			{
				_nodes ??= new Dictionary<string, FeatureToggleTreeNode>();
				_nodes.Add(Guard.Against.NullOrWhiteSpace(featureName), value);
			}
		}
	}

	public bool ContainsKey(string featureName)
	{
		return _nodes?.ContainsKey(featureName) ?? false;
	}

	private readonly Dictionary<string, FeatureToggle> _toggles = new Dictionary<string, FeatureToggle>();
	public Dictionary<string, FeatureToggle>? Toggles => _toggles.Count > 0 ? _toggles : null;

	public void AddToggle(FeatureToggle toggle)
	{
		var t = Guard.Against.Null(toggle);
		_toggles.Add(t.FeatureName, t);
	}
}
