namespace Phyros.ConfigurationSettings.Infrastructure.Default;

public class ConfigurationLocator(IConfigurationMap map) : IConfigurationLocator
{
	public Task<string> GetConfigurationRepository(string configurationKeyValue)
	{
		return Task.FromResult(map.GetValue(configurationKeyValue));
	}

	public Task<string[]> GetKeysByType(string type)
	{
		return Task.FromResult(map.GetKeysByType(type));
	}
}
