using System.Collections;
using Phyros.Configuration.Models.ConfigurationSettings;
using Phyros.Configuration.Models.Tenancy;
using Phyros.ConfigurationSettings.Infrastructure;
using Phyros.OrganizationalUnits;
using Phyros.Tenancy.Infrastructure.Mssql.DataContext;
using Microsoft.EntityFrameworkCore;

namespace Phyros.Tenancy.Infrastructure.Mssql;

public class TenancyRepository : ITenancyRepository, IConfigurationSettingRepository
{
	private readonly TenancyDbContextFactory _tenancyDbContextFactory;
	private readonly ITenancyConnectionStringBuilder _connectionStringBuilder;

	private static readonly string[] _handledKeys =
	[
		ConfigurationKeys.ClientDatabaseName, 
		ConfigurationKeys.ClientDatabasePassword,
		ConfigurationKeys.ClientDatabaseServer, 
		ConfigurationKeys.ClientDatabaseUsername,
		ConfigurationKeys.ClientLegacyTenantId,
		ConfigurationKeys.ClientWebServer,
		ConfigurationKeys.ClientHostName,
		ConfigurationKeys.HardwareServiceBusKey,
		ConfigurationKeys.HardwareServiceBusEncryptedConnectionString
	];

	public TenancyRepository(TenancyDbContextFactory tenancyDbContextFactory, ITenancyConnectionStringBuilder connectionStringBuilder)
	{
		_tenancyDbContextFactory = tenancyDbContextFactory;
		_connectionStringBuilder = connectionStringBuilder;
	}
	public async Task<ClientInformation?> Read(OrganizationalUnit organizationalUnit)
	{
		if (organizationalUnit == "")
		{
			return null;
		}
		await using var context = await _tenancyDbContextFactory();
		var dataModel = await context.Clients.Include(PhyrosClientDataModel => PhyrosClientDataModel.HardwareServiceBus!).SingleOrDefaultAsync(x => x.OrganizationalUnit == organizationalUnit);
		if (dataModel == null)
		{
			return default;
		}
		return new ClientInformation(
			dataModel.OrganizationalUnit, 
			dataModel.HostName, 
			dataModel.DatabaseServer,
			dataModel.DatabaseName ?? String.Empty, 
			dataModel.DatabaseUsername ?? string.Empty, 
			dataModel.DatabasePassword, 
			dataModel.IsActive, 
			dataModel.TenantId, 
			dataModel.WebServer!, 
			dataModel.HardwareServiceBus!.PrimaryKey,
			dataModel.HardwareServiceBus!.PrimaryConnectionString,
			dataModel.HardwareServiceBus!.ServiceBusName
			);
	}

	public async Task<IEnumerable<ClientInformation>> GetTenantsByStatusAsync(bool activeStatus)
	{
		await using var context = await _tenancyDbContextFactory();
		var dataModels = await context.Clients.Where(x => x.IsActive == activeStatus)
			.Include(PhyrosClientDataModel => PhyrosClientDataModel.HardwareServiceBus!).ToListAsync();
		return dataModels.Select(dataModel => new ClientInformation(
			dataModel.OrganizationalUnit, 
			dataModel.HostName, 
			dataModel.DatabaseServer,
			dataModel.DatabaseName ?? String.Empty, 
			dataModel.DatabaseUsername ?? string.Empty, 
			dataModel.DatabasePassword, 
			dataModel.IsActive, 
			dataModel.TenantId, 
			dataModel.WebServer!, 
			dataModel.HardwareServiceBus!.PrimaryKey,
			dataModel.HardwareServiceBus!.PrimaryConnectionString,
			dataModel.HardwareServiceBus!.ServiceBusName));
	}

	public Task Write(ConfigurationSetting configurationSetting)
	{
		throw new InvalidOperationException(
			$"The Configuration service cannot set core values in the 'PhyrosTenantDb' database's 'Tenant' table");
	}

	public async Task<ConfigurationSetting?> Read(OrganizationalUnit organizationalUnit, string key)
	{
		var client = await Read(organizationalUnit);
		if (client == null)
		{
			return null;
		}

		switch (key)
		{
			case ConfigurationKeys.ClientDatabaseName:
				return new ConfigurationSetting()
				{
					Key = key,
					Locked = true,
					OrganizationalUnit = organizationalUnit,
					Value = client.DatabaseName,
					ValueType = "string"
				};
			case ConfigurationKeys.ClientDatabaseUsername:
				return new ConfigurationSetting()
				{
					Key = key,
					Locked = true,
					OrganizationalUnit = organizationalUnit,
					Value = client.DatabaseUserName,
					ValueType = "string"
				};
			case ConfigurationKeys.ClientDatabasePassword:
				return new ConfigurationSetting()
				{
					Key = key,
					Locked = true,
					OrganizationalUnit = organizationalUnit,
					Value = client.DatabasePassword,
					ValueType = "string"
				};
			case ConfigurationKeys.ClientDatabaseServer:
				return new ConfigurationSetting()
				{
					Key = key,
					Locked = true,
					OrganizationalUnit = organizationalUnit,
					Value = client.DatabaseServer,
					ValueType = "string"
				};
			case ConfigurationKeys.ClientDatabaseConnectionString:
				return new ConfigurationSetting()
				{
					Key = key,
					Locked = true,
					OrganizationalUnit = organizationalUnit,
					Value = await _connectionStringBuilder.BuildConnectionString(client),
					ValueType = "string"
				};
			case ConfigurationKeys.ClientLegacyTenantId:
				return new ConfigurationSetting()
				{
					Key = key,
					Locked = true,
					OrganizationalUnit = organizationalUnit,
					Value = client.LegacyTenantId.ToString(),
					ValueType = "string"
				};
			case ConfigurationKeys.ClientHostName:
				return new ConfigurationSetting()
				{
					Key = key,
					Locked = true,
					OrganizationalUnit = organizationalUnit,
					Value = client.HostName,
					ValueType = "string"
				};
			case ConfigurationKeys.ClientWebServer:
				return new ConfigurationSetting()
				{
					Key = key,
					Locked = true,
					OrganizationalUnit = organizationalUnit,
					Value = client.WebServer,
					ValueType = "string"
				};
			case ConfigurationKeys.HardwareServiceBusKey:
				return new ConfigurationSetting()
				{
					Key = key,
					Locked = true,
					OrganizationalUnit = organizationalUnit,
					Value = client.HardwareServiceBusKey,
					ValueType = "string"
				};
			case ConfigurationKeys.HardwareServiceBusEncryptedConnectionString:
				return new ConfigurationSetting()
				{
					Key = key,
					Locked = true,
					OrganizationalUnit = organizationalUnit,
					Value = client.HardwareServiceBusEncryptedConnectionString,
					ValueType = "string"
				};
			case ConfigurationKeys.HardwareServiceBusName:
				return new ConfigurationSetting()
				{
					Key = key,
					Locked = true,
					OrganizationalUnit = organizationalUnit,
					Value = client.HardwareServiceBusName,
					ValueType = "string"
				};
			default:
				throw new InvalidOperationException(
					$"The {nameof(TenancyRepository)} reading from the core 'PhyrosTenantDb' database and 'Tenant' table was asked to provide a value for '{key}' which does not exist.  The configuration setting mapping in the Configuration API  is most likely incorrect.");
		}
	}

	public Task<bool> Remove(OrganizationalUnit organizationalUnit, string key)
	{
		throw new InvalidOperationException(
			$"The Configuration service cannot remove core values in the 'PhyrosTenantDb' database's 'Tenant' table");
	}

	public Task<bool> CheckForKeyExistence(string key)
	{
		return Task.FromResult(_handledKeys.Contains(key));
	}
}
