using Phyros.Configuration.Models.ConfigurationSettings;
using Phyros.ConfigurationSettings.Infrastructure;
using Phyros.OrganizationalUnits;

namespace Phyros.Configuration.Api.Tests.FunctionalTests;

public class InMemoryConfigurationSettingRepository : IConfigurationSettingRepository
{
	public Task Write(ConfigurationSetting configurationSetting)
	{
		throw new NotImplementedException();
	}

	public Task<ConfigurationSetting?> Read(OrganizationalUnit organizationalUnit, string key)
	{
		return Task.FromResult(new ConfigurationSetting
		{
			Value = "testValue",
			Key = key,
			ValueType = "testValueType",
			Locked = false,
			OrganizationalUnit = organizationalUnit
		});
	}

	public Task<bool> Remove(OrganizationalUnit organizationalUnit, string key)
	{
		throw new NotImplementedException();
	}

	public Task<bool> CheckForKeyExistence(string key)
	{
		throw new NotImplementedException();
	}
}

