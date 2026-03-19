namespace Phyros.ConfigurationSettings.Infrastructure.ClientDb.Configuration;

//public class ClientDbConfigurationCacheRepository : IConfigurationSettingRepository
//{
//	private readonly IConfigurationSettingRepository _successor;
//	private readonly ICacheProvider _cache;

//	public ConfigurationCacheChainLink(IConfigurationSettingRepository successor, ICacheProvider cache)
//	{
//		_successor = successor;
//		_cache = cache;
//	}

//	public string GetValue(string tenantName, string key)
//	{
//		return _cache.CachedRetrieve<string>(key, () => _successor.GetValue(tenantName, key));
//	}

//	public void SetValue(string tenantName, string key, string value)
//	{
//		_successor.SetValue(tenantName, key, value);
//		_cache.SetValue(key, value);
//	}

//	public void SetValues(string tenantName, List<KeyValuePair<string, string>> values)
//	{
//		values.ForEach(x => SetValue(tenantName, x.Key, x.Value));
//	}
//}
