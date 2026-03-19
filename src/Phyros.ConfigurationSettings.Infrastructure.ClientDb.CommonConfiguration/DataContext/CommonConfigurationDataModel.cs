using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Phyros.ConfigurationSettings.Infrastructure.ClientDb.CommonConfiguration.DataContext;

[Table("Common_Configuration")]
public class CommonConfigurationDataModel
{
	public CommonConfigurationDataModel()
	{
			IsSignatureCaptureEnabled = false;
			CaptureZipCodeOnAllTransactions = false;
			IsRequiredCaptureZipCode = false;
		}

	[Key]
	public int ApplicationConfigurationId { get; set; }


	[Column(TypeName = "NVARCHAR")]
	[MaxLength(50)]
	public string TenantName { get; set; }

	public int GatewayProcessorId { get; set; }

	[Column(TypeName = "NVARCHAR")]
	[MaxLength(100)]
	public string GatewayCmsSliceKey { get; set; }

	[Column(TypeName = "NVARCHAR")]
	[MaxLength(100)]
	public string GatewayActionUrl { get; set; }

	[Column(TypeName = "NVARCHAR")]
	[MaxLength(100)]
	public string GatewayOnlineKey { get; set; }

	[Column(TypeName = "NVARCHAR")]
	[MaxLength(100)]
	public string GatewayOnlinePin { get; set; }

	[Column(TypeName = "NVARCHAR")]
	[MaxLength(100)]
	public string GatewayApiKey { get; set; }

	[Column(TypeName = "NVARCHAR")]
	[MaxLength(100)]
	public string GatewayMerchantName { get; set; }

	[Column(TypeName = "NVARCHAR")]
	[MaxLength(50)]
	public string PicMonkeyAPIKey { get; set; }

	[Column(TypeName = "NVARCHAR")]
	[MaxLength(50)]
	public string SaltKey { get; set; }

	[Column(TypeName = "NVARCHAR")]
	[MaxLength(50)]
	public string EmailMode { get; set; }

	[Column(TypeName = "NVARCHAR")]
	[MaxLength(4000)]
	public string QaEmailId { get; set; }

	public int PassResetLinkExpiryTime { get; set; }

	[Column(TypeName = "NVARCHAR")]
	[MaxLength(50)]
	public string GridPageSize { get; set; }

	public int GridDefaultPageSize { get; set; }

	[Column(TypeName = "NVARCHAR")]
	[MaxLength(50)]
	public string GatewayToken { get; set; }

	public int MaxLoginAttempt { get; set; }
	
	public int? TimeZoneId { get; set; }

	public short? CultureId { get; set; }

	public short? LocalizationId { get; set; }

	[Required]
	public int UpdatedBy { get; set; }

	[Required]
	public DateTime UpdatedOn { get; set; }

	[Column(TypeName = "NVARCHAR")]
	[MaxLength(20)]
	public string? CompanyName { get; set; }

	[Column(TypeName = "VARCHAR")]
	[MaxLength(20)]
	public string? CountryCode { get; set; }

	public bool IsSemi { get; set; }

	public bool IsSeparatedByLocation { get; set; }

	public bool IsIncludeBillingInfo { get; set; }

	public bool IsAllowCardVisa { get; set; }

	public bool IsAllowCardMaster { get; set; }
	public bool IsAllowCardAmex { get; set; }
	public bool IsAllowCardDiscover { get; set; }

	public int MaxRetryLimit { get; set; }

	public bool IsGiftCardEnabled { get; set; }

	public bool IsSignatureCaptureEnabled { get; set; }

	public bool CaptureZipCodeOnAllTransactions { get; set; }

	public bool IsRequiredCaptureZipCode { get; set; }

	public bool AllowRoundUp { get; set; }

	public bool RestrictEmployeePermissions { get; set; }

	public int? ProductTypeBasedId { get; set; }

	public bool IsSignatureCaptureOnEmployeeRegister { get; set; }

	public bool IsSignatureCaptureOnManageMembership { get; set; }


	public bool IsSignatureCaptureOnBooking { get; set; }

	public bool IsSignatureCaptureOnRentals { get; set; }
	public bool OnScreenTipsEnabled { get; set; }
	public bool EnableFeesNoneCommerce { get; set; }
	public bool IsRequiredCaptureCardKnoxZipCode { get; set; }

	public bool KioskEnabled { get; set; }
	public bool CardKnox3DSVerification { get; set; }

	public string Recaptcha_Key { get; set; }
	public string Recaptcha_Secret { get; set; }
	public int Recaptcha_Attempts { get; set; }
	public decimal Recaptcha_Threshold { get; set; }
	public string Recaptcha_Keyv2 { get; set; }
	public string Recaptcha_Secretv2 { get; set; }
	public bool Recaptcha_EnableLogging { get; set; }
	public string? PayplanNotificationEmail { get; set; }
	public bool IsRegisterManagementReportActive { get; set; }
}
