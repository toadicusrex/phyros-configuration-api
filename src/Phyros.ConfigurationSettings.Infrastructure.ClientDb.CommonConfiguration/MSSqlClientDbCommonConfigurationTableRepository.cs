using System.Reflection;
using Phyros.Configuration.Models.ConfigurationSettings;
using Phyros.Configuration.Models.Exceptions;
using Phyros.ConfigurationSettings.Infrastructure.ClientDb.CommonConfiguration.DataContext;
using Phyros.OrganizationalUnits;
using Microsoft.EntityFrameworkCore;

namespace Phyros.ConfigurationSettings.Infrastructure.ClientDb.CommonConfiguration;

public class MssqlClientDbCommonConfigurationTableRepository(ClientDbCommonConfigurationDataContextFactory contextFactory)
	: IConfigurationSettingRepository
{
	private readonly string[] _lookupKeys = new string[]
	{
											ConfigurationKeys.GatewayProcessor,
											ConfigurationKeys.Culture,
											ConfigurationKeys.Localization
	};

	private Dictionary<string, string> _configurationSettingKeyRedirect = new Dictionary<string, string>()
	{
		{ ConfigurationKeys.ShowZipCodeEntryField, ConfigurationKeys.CaptureZipCodeOnAllTransactions },
		{ ConfigurationKeys.RequireZipCodeEntryField, ConfigurationKeys.IsRequiredCaptureZipCode },
		{ ConfigurationKeys.RequirePaymentZipCode, ConfigurationKeys.IsRequiredCaptureCardKnoxZipCode }
	};

	public async Task<ConfigurationSetting?> Read(OrganizationalUnit organizationalUnit, string key)
	{

		if (String.IsNullOrWhiteSpace(key))
		{
			throw new ArgumentNullException(nameof(key));
		}
		var targetKey = key;

		if (_configurationSettingKeyRedirect.ContainsKey(key))
		{
			targetKey = _configurationSettingKeyRedirect[key];
		}
		if (!_propertyAccessors.ContainsKey(targetKey) && !_lookupKeys.Contains(targetKey))
		{
			throw new PhyrosConfigurationException($"No such property '{targetKey}' exists in the Common_Configuration table.", targetKey, organizationalUnit);
		}

		var dictionary = await GenerateConfigurationDictionary(organizationalUnit);
		var setting = dictionary.GetValueOrDefault(targetKey);
		if (setting == null) {
			return null;
		}
		setting.Key = key;
		return setting;
	}

	public Task<bool> Remove(OrganizationalUnit organizationalUnit, string key)
	{
		throw new PhyrosConfigurationException("Unable to remove values from Common_Configuration at present.  Removing these values may cause programmatic errors.", key, organizationalUnit);
	}

	public Task<bool> CheckForKeyExistence(string key)
	{
		// we can actually check for the key, but that can be a future enhancement.  For now, we really don't care - if the map says a key is in this table, we will just use that
		// as the source of truth.  This call is used when trying to add a configuration setting key to a configuration group... and if it's mapped, it likely exists.
		return Task.FromResult(true);
	}

	public async Task Write(ConfigurationSetting setting)
	{
		if (String.IsNullOrWhiteSpace(setting.Key))
		{
			throw new ArgumentNullException(nameof(setting.Key));
		}
		var targetKey = setting.Key;
		if (_configurationSettingKeyRedirect.ContainsKey(setting.Key))
		{
			targetKey = _configurationSettingKeyRedirect[setting.Key];
		}

		if (!_propertyAccessors.ContainsKey(targetKey))
		{
			throw new PhyrosConfigurationException($"No such property '{targetKey}' exists in the Common_Configuration table.", targetKey, setting.OrganizationalUnit);
		}

		await using var dbContext = await contextFactory(setting.OrganizationalUnit);
		if (dbContext != null)
		{
			var configurationModel = dbContext.Configurations.SingleOrDefault();
			if (configurationModel == null)
			{
				throw new KeyNotFoundException(
					"Unable to locate Common_Configuration record for organizational unit '{organizationalUnit}'.");
			}
			else
			{
				var propertyInfo = configurationModel.GetType().GetProperty(targetKey);
				if (propertyInfo == null)
				{
					throw new Exception(
						$"Unable to find Common_Configuration property property for organizational unit '{setting.OrganizationalUnit}' with name '{targetKey}'.");
				}
				else
				{
					object correctTypeValue = ConvertToTargetType(propertyInfo, setting.Value);
					propertyInfo.SetValue(configurationModel, correctTypeValue, null);
				}
			}

			dbContext.SaveChanges();
		}
	}

	/// <summary>
	/// The types were hardcoded at compile time to avoid assumption that this code is a all type converter. This only supports the legacy CommonConfigurationDataModel
	/// </summary>
	/// <param name="propertyInfo"></param>
	/// <param name="value"></param>
	/// <returns></returns>
	/// <exception cref="NotImplementedException"></exception>
	private object ConvertToTargetType(PropertyInfo propertyInfo, string value)
	{
		var type = propertyInfo.PropertyType;
		var nonNullableType = Nullable.GetUnderlyingType(type) ?? type;
		switch (nonNullableType.Name)
		{
			case nameof(Int32):
				return Int32.Parse(value);
			case nameof(Int16):
				return Int16.Parse(value);
			case nameof(Decimal):
				return Decimal.Parse(value);
			case nameof(Boolean):
				return Boolean.Parse(value);
			case nameof(String):
				return value;
			default: throw new NotImplementedException("Unsupported property type");
		}
	}

	private async Task<Dictionary<string, ConfigurationSetting?>> GenerateConfigurationDictionary(OrganizationalUnit organizationalUnit)
	{
		await using var dbContext = await contextFactory(organizationalUnit);
		if (dbContext != null)
		{
			var configurationModel = await dbContext.Configurations
				.FirstOrDefaultAsync();
			if (configurationModel == null)
			{
				throw new KeyNotFoundException("Unable to locate Common_Configuration.");
			}

			// create a dictionary using the property accessor dictionary (which we already created by looping through all of the 
			// properties of the DataModel - see the PropertyAccessors property).  The key is the name of the property; the value
			// is a function to get the property value from an instance of the DataModel.  So we'll just call that function and
			// create a new dictionary using the property as key, and the value as the value.
			Dictionary<string, ConfigurationSetting?> configurationModelDictionary = _propertyAccessors.Keys.ToDictionary(x => x,
				x => new ConfigurationSetting()
				{
					Key = x,
					Value = _propertyAccessors[x](configurationModel),
					OrganizationalUnit = organizationalUnit,
					Locked = true,
					ValueType = "string"
				});

			// NOTE: The separation of "culture" and "localization" here doesn't make sense.  This is probably the same as the separation of "UI Culture" 
			// (i.e. rendering UI in one culture) versus thread culture (processing stuff in a different culture than the UI culture).  I'm not sure why
			// they are separated, they probably should be combined into a single field.
			var culture = await dbContext.Languages.SingleOrDefaultAsync(x => x.LangId == configurationModel.CultureId);
			if (culture != null)
			{
				configurationModelDictionary.Add(ConfigurationKeys.Culture,
					new ConfigurationSetting()
					{
						Key = ConfigurationKeys.Culture,
						Value = culture.Locale,
						OrganizationalUnit = organizationalUnit,
						Locked = true,
						ValueType = "string"
					});
			}

			var localization =
				await dbContext.Localization.SingleOrDefaultAsync(x => x.LocalizeId == configurationModel.LocalizationId);
			if (localization != null)
			{
				configurationModelDictionary.Add(ConfigurationKeys.Localization,
					new ConfigurationSetting()
					{
						Key = ConfigurationKeys.Localization,
						Value = localization.LocalizeCode,
						OrganizationalUnit = organizationalUnit,
						Locked = true,
						ValueType = "string"
					});
			}

			var gatewayProcessor =
				await dbContext.GatewayProcessors.SingleOrDefaultAsync(x => x.GatewayProcessorId == configurationModel.GatewayProcessorId);
			if (gatewayProcessor != null)
			{
				configurationModelDictionary.Add(ConfigurationKeys.GatewayProcessor,
					new ConfigurationSetting()
					{
						Key = ConfigurationKeys.GatewayProcessor,
						Value = gatewayProcessor.GatewayProcessor,
						OrganizationalUnit = organizationalUnit,
						Locked = true,
						ValueType = "string"
					});
			}

			AddLookupValues(organizationalUnit, configurationModelDictionary);
			return configurationModelDictionary;
		}

		return new();
	}

	private void AddLookupValues(OrganizationalUnit organizationalUnit, Dictionary<string, ConfigurationSetting?> configurationModelDictionary)
	{
		//using (var dbContext = _contextFactory())
		//{
		//	var gatewayProcessorId = int.Parse(configurationModelDictionary[ConfigurationKeys.GatewayProcessorId]?.Value ?? "0");
		//	configurationModelDictionary[ConfigurationKeys.GatewayProcessor] = new ConfigurationSetting()
		//	{
		//		Key = ConfigurationKeys.GatewayProcessorId,
		//		Value = dbContext.GatewayProcessors.FirstOrDefault(c => c.GatewayProcessorId == gatewayProcessorId)
		//			?.GatewayProcessor,
		//		Locked = true,
		//		OrganizationalUnit = organizationalUnit,
		//		ValueType = "int32"
		//	};

		//	var cultureId = int.Parse(configurationModelDictionary[ConfigurationKeys.CultureId] ?? "0");
		//	configurationModelDictionary[ConfigurationKeys.Culture] = dbContext.Languages.FirstOrDefault(c => c.LangId == cultureId)?.Locale;

		//	var localizationId = int.Parse(configurationModelDictionary[ConfigurationKeys.LocalizationId] ?? "0");
		//	configurationModelDictionary[ConfigurationKeys.Localization] = dbContext.Localization
		//			.FirstOrDefault(c => c.LocalizeId == localizationId)?.LocalizeCode;
		//}
	}

	/// <summary>
	/// Because the Common_Configuration table contains a finite number of columns in a single row, we will return a single object
	/// from the database.  We derive a set of accessors via reflection, but we will store the accessors so that they can be reused,
	/// enhancing performance and avoiding the performance hit of using reflection repeatedly.  The keys for the dictionary are the
	/// names of the properties of the objects; the values are functions that will return the property value for an instance of the
	/// configuration object. 
	/// </summary>
	private static readonly IDictionary<string, ClientDbCommonConfigurationDataModelPropertyAccessor> _propertyAccessors =
			typeof(CommonConfigurationDataModel)
			.GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Public | BindingFlags.Instance).ToDictionary
			(
							propInfo => propInfo.Name,
							propInfo => (ClientDbCommonConfigurationDataModelPropertyAccessor)(source => propInfo!.GetValue(source, null)?.ToString())
			);
}
