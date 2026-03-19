namespace Phyros.ConfigurationSettings.Infrastructure.TenancyDatabase.ServiceBus;

//	public class ServiceBusConfigurationRepository(ITenancyConfigurationService tenancyConfigurationService, ServiceBusConfigurationDbContextFactory contextFactory)
//		: IConfigurationSettingRepository
//	{
//		private const string Query = @"SELECT 
//TOP 1
//	tsb.Name,
//	sbt.Name AS ServiceBusType,
//	sb.PrimaryKey,
//	sb.SecondaryKey,
//	sb.PrimaryConnectionString,
//	sb.SecondaryConnectionString
//FROM 
//  [dbo].[Tenant] tenant
//	JOIN [dbo].[ServiceBus] sb ON sb.ServiceBusId = tenant.ServiceBusId
//	JOIN [dbo].[ServiceBusType] sbt on sbt.ServiceBusTypeId = sb.ServiceBusTypeId
//WHERE tenant.TenantName = @ConfigurationCacheRepository";


//		public void Write(ConfigurationSetting configurationSetting)
//		{
//			throw new NotImplementedException();
//		}

//		public ConfigurationSetting? Read(OrganizationalUnit organizationalUnit, string key)
//		{
//			using (var context = contextFactory())
//			{
//				return context.Database
//					.SqlQuery<ServiceBusConfiguration>(Query, FormattableString.Invariant("@ConfigurationCacheRepository", organizationalUnit));
//			}
//		}
//	}
