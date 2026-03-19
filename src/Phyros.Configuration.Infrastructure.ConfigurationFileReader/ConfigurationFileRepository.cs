using Phyros.Configuration.Models.ConfigurationSettings;
using Phyros.Configuration.Models.Exceptions;
using Phyros.OrganizationalUnits;
using Microsoft.Extensions.Configuration;

namespace Phyros.ConfigurationSettings.Infrastructure.ConfigurationFileReader;

public class ConfigurationFileRepository(IConfiguration configuration) : IConfigurationSettingRepository
{
	private IConfiguration Configuration { get; } = configuration;


	public Task Write(ConfigurationSetting configurationSetting)
	{
		throw new Exception("Unable to set a configuration value in the appsettings of the Configuration service.");
	}

	public Task<ConfigurationSetting?> Read(OrganizationalUnit organizationalUnit, string key)
	{
		if (string.IsNullOrWhiteSpace(key))
		{
			throw new ArgumentNullException(nameof(key));
		}

		var isAConnectionString = Configuration.GetConnectionString(key) != null;
		return Task.FromResult((ConfigurationSetting?)new ConfigurationSetting()
		{
			OrganizationalUnit = string.Empty,
			Locked = true,
			Value = Configuration[key] ?? Configuration.GetConnectionString(key),
			Key = key,
			ValueType = isAConnectionString ? "ConnectionString" : "string"
		});
	}

	public Task<bool> Remove(OrganizationalUnit organizationalUnit, string key)
	{
		throw new PhyrosConfigurationException("Unable to remove values from appsettings.", key, organizationalUnit);
	}

	public Task<bool> CheckForKeyExistence(string key)
	{
		return Task.FromResult(Configuration[key] != null || Configuration.GetConnectionString(key) != null);
	}
}
