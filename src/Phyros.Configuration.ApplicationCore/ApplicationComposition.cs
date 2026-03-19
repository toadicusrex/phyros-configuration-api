using Phyros.Configuration.Engines;
using Phyros.Configuration.Engines.Default;
using Phyros.Configuration.Engines.Default.FeatureToggles;
using Phyros.Configuration.Engines.FeatureToggles;
using Phyros.Configuration.Infrastructure;
using Phyros.Configuration.Infrastructure.Mssql;
using Phyros.Configuration.Infrastructure.Mssql.ClientDb.FeatureToggles;
using Phyros.Configuration.Infrastructure.Mssql.ClientDb.FeatureToggles.DataContext;
using Phyros.Configuration.Infrastructure.Mssql.FeatureToggleDataStore;
using Phyros.Configuration.Managers;
using Phyros.Configuration.Managers.Default;
using Phyros.Configuration.Models.ConfigurationSettings;
using Phyros.ConfigurationEvents.Infrastructure;
using Phyros.ConfigurationEvents.Infrastructure.MassTransit;
using Phyros.ConfigurationSettings.Infrastructure;
using Phyros.ConfigurationSettings.Infrastructure.ClientDb.CommonConfiguration;
using Phyros.ConfigurationSettings.Infrastructure.ClientDb.CommonConfiguration.DataContext;
using Phyros.ConfigurationSettings.Infrastructure.ClientDb.Configuration;
using Phyros.ConfigurationSettings.Infrastructure.ClientDb.Configuration.DataContext;
using Phyros.ConfigurationSettings.Infrastructure.ConfigurationFileReader;
using Phyros.ConfigurationSettings.Infrastructure.Default;
using Phyros.FeatureToggles.Infrastructure;
using AutoMapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SimpleInjector;

namespace Phyros.Configuration.ApplicationCore;

// TODO: Remove SimpleInjector usage
public static class ApplicationComposition
{
	public const string PhyrosTenancyDbName = "TenancyDatabase";
	public const string ConfigurationsDbConnectionStringName = "ConfigurationDatabase";

	public static void Compose(IConfiguration configuration, Container container,
		 Action<Container> applicationRegistrations,
		 Profile[] mappingProfiles)
	{
		container.ConfigureAutomapper(mappingProfiles);
		container.Register<IConfigurationSettingKeyRepository, DefaultConfigurationSettingRepository>();
		container.Register<ConfigurationFileRepository>();
		container.Register<MssqlClientDbCommonConfigurationTableRepository>();
		container.Register<MsSqlClientDbConfigurationTableRepository>();
		container.Register<DefaultConfigurationSettingRepository>();
		container.Register<ConfigurationSettingRepositoryFactory>(() =>
		{
			return (configurationSource) =>
			{
				IConfigurationSettingRepository retVal;
				switch (configurationSource)
				{
					case ConfigurationSourceKinds.ClientDbCommonConfigurationTable:
						retVal = container.GetInstance<MssqlClientDbCommonConfigurationTableRepository>();
						break;

					case ConfigurationSourceKinds.ConfigurationFile:
						retVal = container.GetInstance<ConfigurationFileRepository>();
						break;

					case ConfigurationSourceKinds.ClientDbConfigurationTable:
						retVal = container.GetInstance<MsSqlClientDbConfigurationTableRepository>();
						break;

					default:
						retVal = container.GetInstance<DefaultConfigurationSettingRepository>();
						break;
				}
				return Task.FromResult(retVal);
			};
		});

		//container.Register<ServiceBusConfigurationSettingRepository>();
		container.RegisterSingleton<IConfigurationMap, ConfigurationMap>();
		container.RegisterSingleton<IConfigurationLocator, ConfigurationLocator>();

		container.Register<IConfigurationSettingManager, ConfigurationSettingManager>();
		container.RegisterSingleton<ChainedConfigurationSettingContainer>();

		ChainOfResponsibilityBuilder.Create<IConfigurationSettingRepository>()
				//.AddChainLink<ConfigurationCacheChainLink>()
				.AddChainLink<MultipleConfigurationSourceRoutingRepository>()
				.RegisterWithSimpleInjector(container);

		//var inMemoryCache = new InMemoryCacheProvider(new MemoryCache(new MemoryCacheOptions()), new TimeSpan(0, 5, 0));

		//container.RegisterSingleton<ICacheProvider>(() => inMemoryCache);
		//container.RegisterSingleton<ICacheAsyncProvider>(() => inMemoryCache);

		container.Register<IConfigurationSettingGroupManager, ConfigurationSettingGroupManager>();
		container.Register<IConfigurationSettingGroupRepository, ConfigurationSettingGroupRepository>();

		container.Register<IDomainEventPublisher, DomainEventPublisher>();

		container.Register<IFeatureToggleManager, FeatureToggleManager>();
		container.Register<IFeatureToggleTreeFactory, FeatureToggleTreeFactory>();
		container.Register<IFeatureToggleRepository, FeatureToggleRepository>();
		container.Register<IClientDatabaseFeatureToggleRepository, ClientDatabaseFeatureToggleRepository>();

		applicationRegistrations(container);
	}
}
