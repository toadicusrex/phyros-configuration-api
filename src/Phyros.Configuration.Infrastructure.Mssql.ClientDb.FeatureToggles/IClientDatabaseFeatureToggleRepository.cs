
using Phyros.OrganizationalUnits;

namespace Phyros.Configuration.Infrastructure.Mssql.ClientDb.FeatureToggles;

public interface IClientDatabaseFeatureToggleRepository
{
	Task<IEnumerable<ClientFeatureToggle>> ReadAllFeatureToggles(OrganizationalUnit organizationalUnit);
	Task SetFeatureToggle(OrganizationalUnit organizationalUnit, ClientFeatureToggle featureToggle);
}
