namespace Phyros.ConfigurationSettings.Infrastructure;

public interface IConfigurationMap
{
	string GetValue(string configurationKey);
	string[] GetAllKeys();
	string[] GetKeysByType(string type);
}
