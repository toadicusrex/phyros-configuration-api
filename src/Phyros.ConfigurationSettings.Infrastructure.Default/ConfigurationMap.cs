using Phyros.Configuration.Models.ConfigurationSettings;

namespace Phyros.ConfigurationSettings.Infrastructure.Default;

public class ConfigurationMap : IConfigurationMap
{
	private static readonly Dictionary<string, string> Map;

	static ConfigurationMap()
	{
		var list = new List<KeyValuePair<string, string>>()
		{
			{ ConfigurationKeys.Environment, ConfigurationSourceKinds.ConfigurationFile },
			{ ConfigurationKeys.ServiceBusConnectionString, ConfigurationSourceKinds.ConfigurationFile },
			{ ConfigurationKeys.TenancyDbConnectionString, ConfigurationSourceKinds.ConfigurationFile },
			{ ConfigurationKeys.MonolithDeploymentGroup, ConfigurationSourceKinds.ConfigurationDatabase },
			{ ConfigurationKeys.AllowRoundUp, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.CaptureZipCodeOnAllTransactions, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.CardKnox3DsVerification, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.CardKnoxEnvironment, ConfigurationSourceKinds.ClientDbConfigurationTable },
			{ ConfigurationKeys.CompanyName, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.CountryCode, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.CreditCardHackDetectionItemLifespan, ConfigurationSourceKinds.ClientDbConfigurationTable },
			{ ConfigurationKeys.CreditCardHackDetectionMaxAttemptsPerIpAddress, ConfigurationSourceKinds.ClientDbConfigurationTable },
			{ ConfigurationKeys.CreditCardHackDetectionMaxFailedAttempts, ConfigurationSourceKinds.ClientDbConfigurationTable },
			{ ConfigurationKeys.Culture, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.CultureId, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.EmailMode, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.EnableFeesNoneCommerce, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.GatewayActionUrl, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.GatewayApiKey, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.GatewayCmsSliceKey, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.GatewayMerchantName, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.GatewayOnlineKey, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.GatewayOnlinePin, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.GatewayProcessor, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.GatewayProcessorId, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.GatewayToken, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.GridDefaultPageSize, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.GridPageSize, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.IsAllowCardAmex, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.IsAllowCardDiscover, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.IsAllowCardMaster, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.IsAllowCardVisa, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.IsGiftCardEnabled, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.IsIncludeBillingInfo, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.IsMigrateAppSettingsDone,  ConfigurationSourceKinds.ClientDbConfigurationTable },
			{ ConfigurationKeys.IsMigrateCommonConfigurationDone,  ConfigurationSourceKinds.ClientDbConfigurationTable },
			{ ConfigurationKeys.IsRegisterManagementReportActive, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.IsRequiredCaptureCardKnoxZipCode, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.IsRequiredCaptureZipCode, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.IsSemi, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.IsSeparatedByLocation, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.IsSignatureCaptureEnabled, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.IsSignatureCaptureOnBooking, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.IsSignatureCaptureOnEmployeeRegister, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.IsSignatureCaptureOnManageMembership, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.IsSignatureCaptureOnRentals, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.KioskEnabled, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.Localization, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.LocalizationId, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.MaxLoginAttempt, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.MaxRetryLimit, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.OnScreenTipsEnabled, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.PassResetLinkExpiryTime, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.PayPlanNotificationEmail, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.PicMonkeyApiKey, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.ProductTypeBasedId, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.QaEmailId, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.RecaptchaAttempts, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.RecaptchaEnableLogging, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.RecaptchaKey, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.RecaptchaKeyV2, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.RecaptchaSecret, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.RecaptchaSecretV2, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.RecaptchaThreshold, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.RestrictEmployeePermissions, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.SalesTaxCalculationGranularity, ConfigurationSourceKinds.ClientDbConfigurationTable },
			{ ConfigurationKeys.SalesTaxCalculationRoundingMethod, ConfigurationSourceKinds.ClientDbConfigurationTable },
			{ ConfigurationKeys.SaltKey, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.TimeZoneId, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.ClientDatabaseName, ConfigurationSourceKinds.TenancyDatabase },
			{ ConfigurationKeys.ClientDatabasePassword, ConfigurationSourceKinds.TenancyDatabase },
			{ ConfigurationKeys.ClientDatabaseServer, ConfigurationSourceKinds.TenancyDatabase },
			{ ConfigurationKeys.ClientDatabaseUsername, ConfigurationSourceKinds.TenancyDatabase },
			{ ConfigurationKeys.ClientDatabaseConnectionString, ConfigurationSourceKinds.TenancyDatabase },
			{ ConfigurationKeys.ClientWebServer, ConfigurationSourceKinds.TenancyDatabase },
			{ ConfigurationKeys.ClientHostName, ConfigurationSourceKinds.TenancyDatabase },
			{ ConfigurationKeys.ClientLegacyTenantId, ConfigurationSourceKinds.TenancyDatabase },
			{ ConfigurationKeys.HardwareServiceBusKey, ConfigurationSourceKinds.TenancyDatabase },
			{ ConfigurationKeys.HardwareServiceBusEncryptedConnectionString, ConfigurationSourceKinds.TenancyDatabase },
			{ ConfigurationKeys.HardwareServiceBusName, ConfigurationSourceKinds.TenancyDatabase },
			{ ConfigurationKeys.RequireZipCodeEntryField, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.ShowZipCodeEntryField, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
			{ ConfigurationKeys.RequirePaymentZipCode, ConfigurationSourceKinds.ClientDbCommonConfigurationTable },
		};

		var duplicateKeys = list.GroupBy(x => x.Key).Where(grouping => grouping.Count() > 1).Select(x => x.Key).ToArray();
		if (duplicateKeys.Any())
		{
			throw new Exception(
				$"Duplicate keys detected in ConfigurationMap constructor. Keys are '{String.Join(", ", duplicateKeys)}'");
		}
		Map = list.ToDictionary(x => x.Key, x => x.Value);
	}

	public string GetValue(string configurationKey)
	{
		if (String.IsNullOrWhiteSpace(configurationKey))
		{
			throw new ArgumentNullException(nameof(configurationKey));
		}

		return Map.GetValueOrDefault(configurationKey, ConfigurationSourceKinds.ConfigurationDatabase);
	}

	public string[] GetAllKeys()
	{
		return Map.Select(x => x.Key).ToArray();
	}

	public string[] GetKeysByType(string type)
	{
		return Map.Where(m => m.Value == type).Select(m => m.Key).ToArray();
	}
}
