using Phyros.Configuration.Infrastructure.Mssql.DataContext;
using Phyros.Configuration.Models.ConfigurationSettings;
using AutoMapper;

namespace Phyros.Configuration.Infrastructure.Mssql.MappingProfiles;

public class ConfigurationMappingProfile : Profile
{
	public ConfigurationMappingProfile()
	{
		CreateMap<ConfigurationSettingDataModel, ConfigurationSetting>().ReverseMap();
	}
}
