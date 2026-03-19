using System.Collections;
using Phyros.Configuration.Models.Tenancy;
using Phyros.OrganizationalUnits;

namespace Phyros.Tenancy.Infrastructure;

public interface ITenancyRepository
{
	Task<ClientInformation?> Read(OrganizationalUnit organizationalUnit);
	Task<IEnumerable<ClientInformation>> GetTenantsByStatusAsync(bool activeStatus);
}
