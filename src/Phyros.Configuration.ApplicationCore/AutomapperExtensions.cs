using Phyros.Configuration.Infrastructure.Mssql.MappingProfiles;
using AutoMapper;
using SimpleInjector;

namespace Phyros.Configuration.ApplicationCore;

public static class AutomapperExtensions
{
	public static void ConfigureAutomapper(this Container container, IEnumerable<Profile> mapperProfiles)
	{
		var config = new MapperConfiguration(cfg =>
		{
			cfg.AllowNullCollections = true;
			if (mapperProfiles.Any())
			{
				cfg.AddProfiles(mapperProfiles);
			}
			cfg.AddProfile<ConfigurationMappingProfile>();
		});

		container.RegisterInstance(config);
		container.RegisterInstance(config.CreateMapper(container.GetInstance));
	}
}
