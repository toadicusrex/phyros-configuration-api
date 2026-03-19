namespace Phyros.ConfigurationSettings.Infrastructure.Default;

internal static class ListOfKeyValuesExtension
{
	public static void Add(this List<KeyValuePair<string, string>> list, string key, string value)
	{
			list.Add(new KeyValuePair<string, string>(key, value));
		}
}
