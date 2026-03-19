using Phyros.Configuration.Api.Dtos.Configurations;
using Phyros.Configuration.Api.Dtos.Deployments;
using Phyros.Configuration.Api.MappingProfiles;
using Phyros.Configuration.Models.ConfigurationSettings;
using Phyros.Configuration.Utilities;
using Phyros.Deployments.Models;
using AutoMapper;
using FluentAssertions;
using Xunit;

namespace Phyros.Configuration.Api.Tests.MappingProfiles;

public class ConfigurationProfileTests
{
	private readonly IMapper _mapper;

	public ConfigurationProfileTests()
	{
		var configuration = new MapperConfiguration(cfg =>
		{
			cfg.AddProfile<ConfigurationProfile>();
		});
		_mapper = configuration.CreateMapper();
	}

	[Fact]
	public void ConfigurationSettingToConfigurationSettingDtoMappingTest()
	{
		var setting = new ConfigurationSetting
		{
			OrganizationalUnit = "OrganizationalUnit",
			Key = "key",
			Value = "value",
			ValueType = "valueType",
			Locked = true
		};
		var result = _mapper.Map<ConfigurationSettingDto>(setting);

		result.Value.Should().Be(setting.Value);
		result.ValueType.Should().Be(setting.ValueType);
		result.Locked.Should().BeTrue();
	}

	[Fact]
	public void ConfigurationSettingDtoToConfigurationSettingMappingTest()
	{
		var setting = new ConfigurationSettingDto
		{
			Value = "value",
			ValueType = "valueType",
			Locked = true
		};
		var result = _mapper.Map<ConfigurationSetting>(setting);

		result.Value.Should().Be(setting.Value);
		result.ValueType.Should().Be(setting.ValueType);
		result.Locked.Should().BeTrue();
	}

	[Fact]
	public void UpgradeAdviceToMonolithDeploymentResponseMappingTests()
	{
		var deployment = new DeploymentAdvice()
		{
			OrganizationalUnit = "OrganizationalUnit",
			DeploymentGroup = "DeploymentGroup",
			IsActive = true,
			CurrentDeployment = new CurrentDeployment
			{
				TimeStampUtc = DateTime.UtcNow,
				Version = "1.2.3".GetSemanticVersion()
			}
		};

		var result = _mapper.Map<MonolithDeploymentAdviceDto>(deployment);

		result.OrganizationalUnit.Should().Be(deployment.OrganizationalUnit);
		result.DeploymentGroup.Should().Be(deployment.DeploymentGroup);
		result.IsActive.Should().BeTrue();
		result.CurrentDeployment.TimeStampUtc.Should().Be(deployment.CurrentDeployment.TimeStampUtc);
		result.CurrentDeployment.Version.Should().Be(deployment.CurrentDeployment.Version.ToString());
	}
}
