namespace Phyros.ConfigurationSettings.Infrastructure;

public interface IConfigurationLocator
{
	Task<string> GetConfigurationRepository(string configurationKeyValue);
	Task<string[]> GetKeysByType(string type);
}
