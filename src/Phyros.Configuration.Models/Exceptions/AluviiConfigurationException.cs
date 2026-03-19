using Phyros.OrganizationalUnits;

namespace Phyros.Configuration.Models.Exceptions;

public class PhyrosConfigurationException(string message, string requestedConfigurationKey, OrganizationalUnit organizationalUnit) : Exception(message)
{
	public string RequestedConfigurationKey { get; } = requestedConfigurationKey;
	public OrganizationalUnit OrganizationalUnit { get; } = organizationalUnit;
}
