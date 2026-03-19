using Phyros.Configuration.Api.Dtos.FeatureToggles;
using Phyros.FeatureToggles.Models;
using AutoMapper;

namespace Phyros.Configuration.Api.MappingProfiles;

public class FeatureToggleProfile : Profile
{
	public FeatureToggleProfile()
	{
		CreateMap<FeatureToggle, FeatureToggleDto>()
			.ForMember(dest => dest.Enabled, opt => opt.MapFrom(src => ((SimpleFeatureToggleValueRule)src.ValueRule).Enabled))
			;
		CreateMap<FeatureToggleDto, FeatureToggle>()
			.ForMember(dest => dest.ValueRule, opt => opt.MapFrom(src => new SimpleFeatureToggleValueRule(src.Enabled)))
			;
		CreateMap<FeatureToggle, FeatureToggleWithOrganizationalUnitDto>()
			.ForMember(dest => dest.Enabled, opt => opt.MapFrom(src => ((SimpleFeatureToggleValueRule)src.ValueRule).Enabled))
			.ForMember(dest => dest.OrganizationalUnit, opt => opt.MapFrom(src => src.OrganizationalUnit.ToString()))
			;
		CreateMap<FeatureToggleTreeNode, FeatureToggleTreeNodeDto>()
			.ForMember(dest => dest.Nodes, opt => opt.MapFrom(src => src.Nodes));
	}
}
