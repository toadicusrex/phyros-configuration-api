using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ardalis.GuardClauses;

namespace Phyros.Configuration.Models.Tenancy;
public class ClientInformation
{
	public ClientInformation(string tenantName, string hostName, string databaseServer, string databaseName,
		string databaseUserName, string databasePassword, bool isActive, int legacyTenantId, 
		string webServer, string hardwareServiceBusKey, string hardwareServiceBusConnectionString, string hardwareServiceBusName)
	{
		TenantName = Guard.Against.NullOrWhiteSpace(tenantName);
		HostName = Guard.Against.NullOrWhiteSpace(hostName);
		DatabaseServer = Guard.Against.NullOrWhiteSpace(databaseServer);
		DatabaseName = Guard.Against.NullOrWhiteSpace(databaseName);
		DatabaseUserName = Guard.Against.NullOrWhiteSpace(databaseUserName);
		DatabasePassword = Guard.Against.NullOrWhiteSpace(databasePassword);
		IsActive = isActive;
		LegacyTenantId = Guard.Against.NegativeOrZero(legacyTenantId);
		WebServer = webServer;
		HardwareServiceBusKey = Guard.Against.NullOrWhiteSpace(hardwareServiceBusKey);
		HardwareServiceBusEncryptedConnectionString = Guard.Against.NullOrWhiteSpace(hardwareServiceBusConnectionString);
		HardwareServiceBusName = Guard.Against.NullOrWhiteSpace(hardwareServiceBusName);
	}

	public string TenantName { get; }
	public string HostName { get; }
	public string DatabaseServer { get; }
	public string DatabaseName { get; }
	public string DatabaseUserName { get; }
	public string DatabasePassword { get; }
	public bool IsActive { get; }
	public int LegacyTenantId { get; set; }
	public string? WebServer { get; set; }
	public string HardwareServiceBusEncryptedConnectionString { get; set; }
	public string HardwareServiceBusKey { get; set; }
	public string HardwareServiceBusName { get; set; }
}
