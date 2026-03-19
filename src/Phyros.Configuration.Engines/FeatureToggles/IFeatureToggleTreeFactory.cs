using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Phyros.FeatureToggles.Models;
using Phyros.OrganizationalUnits;

namespace Phyros.Configuration.Engines.FeatureToggles;
public interface IFeatureToggleTreeFactory
{
	Task<FeatureToggleTreeNode> ConstructTree(OrganizationalUnit pruneToOrganizationalUnit);
}
