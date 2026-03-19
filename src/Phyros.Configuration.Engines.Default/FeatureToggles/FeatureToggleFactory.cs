using Phyros.Configuration.Engines.FeatureToggles;
using Phyros.FeatureToggles.Infrastructure;
using Phyros.FeatureToggles.Models;
using Phyros.OrganizationalUnits;

namespace Phyros.Configuration.Engines.Default.FeatureToggles;
public class FeatureToggleTreeFactory : IFeatureToggleTreeFactory
{
	private readonly IFeatureToggleRepository _repository;

	public FeatureToggleTreeFactory(IFeatureToggleRepository repository)
	{
		_repository = repository;
	}
	public async Task<FeatureToggleTreeNode> ConstructTree(OrganizationalUnit pruneToOrganizationalUnit)
	{
		var featureToggles = (await _repository.ReadAll(pruneToOrganizationalUnit)).ToList()!;
		var tree = new FeatureToggleTreeNode();
		foreach (var toggle in featureToggles)
		{
			var nodes = toggle.OrganizationalUnit.Nodes;
			if (nodes.Length == 1)
			{
				tree.AddToggle(toggle);
			}
			else
			{
				// we reverse the nodes because they go from most specific to most general; the tree is build in order of generality, with leaves being the most specific.
				// we skip the first node because that's the "Phyros" node.
				// the third parameter, nodeDepth we start at 0 as we begin the recursion.
				AddToggle(tree, toggle.OrganizationalUnit.Nodes.Reverse().Skip(1).ToArray(), 0, toggle);
			}
		}

		return tree;
	}

	private void AddToggle(FeatureToggleTreeNode tree, string[] organizationalUnitNodes, int nodeDepth, FeatureToggle toggle)
	{
		// if our recursion has found the target node, add it.
		if (organizationalUnitNodes.Length == nodeDepth)
		{
			tree.AddToggle(toggle);
			return;
		}

		// add the new tree node, and recurse on it.
		var currentOrganizationalUnitNode = organizationalUnitNodes[nodeDepth];
		if (!tree.ContainsKey(currentOrganizationalUnitNode))
		{
			tree[currentOrganizationalUnitNode] = new FeatureToggleTreeNode(); 
		}
		AddToggle(tree[currentOrganizationalUnitNode], organizationalUnitNodes, ++nodeDepth, toggle);
	}
}
