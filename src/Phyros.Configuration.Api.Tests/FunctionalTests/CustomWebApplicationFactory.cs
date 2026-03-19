using Phyros.Configuration.Api.MappingProfiles;
using Phyros.Configuration.ApplicationCore;
using Phyros.Configuration.Infrastructure.Mssql;
using Phyros.Configuration.Infrastructure.Mssql.DataContext;
using Phyros.Configuration.Infrastructure.Mssql.FeatureToggleDataStore.DataContext;
using Phyros.Configuration.Managers;
using Phyros.Configuration.Managers.Default;
using Phyros.Configuration.Models.ConfigurationSettings;
using Phyros.ConfigurationEvents.Infrastructure;
using Phyros.ConfigurationEvents.Infrastructure.MassTransit;
using Phyros.ConfigurationSettings.Infrastructure;
using Phyros.ConfigurationSettings.Infrastructure.Default;
using Phyros.OrganizationalUnits;
using AutoMapper;
using FluentAssertions.Common;
using MassTransit.Configuration;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SimpleInjector;
using SimpleInjector.Lifestyles;

namespace Phyros.Configuration.Api.Tests.FunctionalTests;

public class CustomWebApplicationFactory<TProgram> : WebApplicationFactory<TProgram> where TProgram : class
{
	/// <summary>
	/// Overriding CreateHost to avoid creating a separate ServiceProvider per this thread:
	/// https://github.com/dotnet-architecture/eShopOnWeb/issues/465
	/// </summary>
	/// <param name="builder"></param>
	/// <returns></returns>
	protected override IHost CreateHost(IHostBuilder builder)
	{
		builder.UseEnvironment("FunctionalTests"); // avoid production settings and services like email sending
		var host = builder.Build();
		host.Start();

		// Get the SimpleInjector container
		var container = host.Services.GetRequiredService<Container>();

		// Get service provider.
		var serviceProvider = host.Services;

		using (AsyncScopedLifestyle.BeginScope(container))
		{
			var repo = container.GetInstance<DefaultConfigurationSettingRepository>();
			if (!repo.CheckForKeyExistence(Constants.TestKey).GetAwaiter().GetResult())
			{
				var oUnit = OrganizationalUnit.Parse(Constants.TestOrganization);
				var configSetting = new ConfigurationSetting()
				{
					OrganizationalUnit = oUnit,
					Key = Constants.TestKey,
					Value = Constants.TestValue,
					ValueType = Constants.TestValueType,
					Locked = false
				};
				repo.Write(configSetting).Wait();
			}
		}

		return host;
	}

	protected override void ConfigureWebHost(IWebHostBuilder builder)
	{
		builder
				.ConfigureServices(services =>
				{
					//Configure test dependencies here

					// Remove existing DbContextFactory registrations
					var dbContextFactoryDescriptors = services.Where(d =>
						d.ServiceType == typeof(IDbContextFactory<ConfigurationDbContext>) ||
						d.ServiceType == typeof(IDbContextFactory<FeatureToggleDataContext>));

					foreach (var descriptor in dbContextFactoryDescriptors)
					{
						services.Remove(descriptor);
					}

					// Remove existing DbContext registrations
					var dbContextDescriptors = services.Where(d =>
								d.ServiceType == typeof(DbContextOptions<ConfigurationDbContext>) ||
								d.ServiceType == typeof(DbContextOptions<FeatureToggleDataContext>));

					foreach (var descriptor in dbContextDescriptors)
					{
						services.Remove(descriptor);
					}

					// Add DbContextFactory with InMemory database
					services.AddDbContextFactory<ConfigurationDbContext>(options =>
					{
						options.UseInMemoryDatabase(Guid.NewGuid().ToString());
					});

					services.AddDbContextFactory<FeatureToggleDataContext>(options =>
					{
						options.UseInMemoryDatabase(Guid.NewGuid().ToString());
					});

					RemoveServiceIfExists(services, typeof(IConfigurationSettingManager));
					services.AddScoped<IConfigurationSettingManager, ConfigurationSettingManager>();

					RemoveServiceIfExists(services, typeof(IConfigurationSettingRepository));
					services.AddScoped<IConfigurationSettingRepository, DefaultConfigurationSettingRepository>();

					RemoveServiceIfExists(services, typeof(IConfigurationSettingGroupRepository));
					services.AddScoped<IConfigurationSettingGroupRepository, ConfigurationSettingGroupRepository>();

					RemoveServiceIfExists(services, typeof(IDomainEventPublisher));
					services.AddScoped<IDomainEventPublisher, DomainEventPublisher>();

					RemoveServiceIfExists(services, typeof(IConfigurationSettingKeyRepository));
					services.AddScoped<IConfigurationSettingKeyRepository, DefaultConfigurationSettingRepository>();

					RemoveServiceIfExists(services, typeof(IConfigurationMap));
					services.AddScoped<IConfigurationMap, ConfigurationMap>();

					RemoveServiceIfExists(services, typeof(ChainedConfigurationSettingContainer));
					services.AddScoped<ChainedConfigurationSettingContainer>();


					// Remove existing IMapper registration
					RemoveServiceIfExists(services, typeof(IMapper));

					var config = new MapperConfiguration(cfg =>
					{
						cfg.AddProfile<ConfigurationProfile>();
						cfg.AddProfile<FeatureToggleProfile>();
					});

					services.AddSingleton(config);
					services.AddSingleton<IMapper>(sp => config.CreateMapper());

				});

	}

	private void RemoveServiceIfExists(IServiceCollection services, Type serviceType)
	{
		var descriptor = services.FirstOrDefault(d => d.ServiceType == serviceType);
		if (descriptor != null)
		{
			services.Remove(descriptor);
		}
	}
}

