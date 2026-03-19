using Phyros.Configuration.Api.Dtos.Configurations;
using Phyros.Configuration.Api.Dtos.Deployments;
using Phyros.Configuration.Models.ConfigurationSettings;
using Phyros.Deployments.Models;
using AutoMapper;

namespace Phyros.Configuration.Api.MappingProfiles;

public class ConfigurationProfile : Profile
{
	public ConfigurationProfile()
	{
		CreateMap<ConfigurationSetting, ConfigurationSettingWithOrganizationalUnitDto>().ReverseMap();
		CreateMap<ConfigurationSetting, ConfigurationSettingDto>().ReverseMap();
		CreateMap<DeploymentAdvice, MonolithDeploymentAdviceDto>()
			.ForMember(dest => dest.ChangeKind, opt => opt.MapFrom(src => src.ChangeKind.ToString()));
		CreateMap<CurrentDeployment, CurrentDeploymentDto>()
			.ForMember(x => x.Version, opt => opt.MapFrom(dst => dst.Version.ToString()));
	}
}
