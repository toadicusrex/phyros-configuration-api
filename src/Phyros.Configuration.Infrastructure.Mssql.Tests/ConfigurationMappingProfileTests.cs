using Phyros.Configuration.Infrastructure.Mssql.DataContext;
using Phyros.Configuration.Infrastructure.Mssql.MappingProfiles;
using Phyros.Configuration.Models.ConfigurationSettings;
using AutoMapper;
using FluentAssertions;
using Xunit;

namespace Phyros.Configuration.Infrastructure.Mssql.Tests;

public class ConfigurationMappingProfileTests
{
	private readonly IMapper _mapper;
	public ConfigurationMappingProfileTests()
	{
		var config = new MapperConfiguration(cfg =>
		{
			cfg.AddProfile(new ConfigurationMappingProfile());
		});
		_mapper = config.CreateMapper();
	}

	[Fact]
	public void DataModelConfigurationSettingMappingTest()
	{
		var setting = new ConfigurationSettingDataModel
		{
			OrganizationalUnit = "",
			Key = "key",
			Value = "value",
			ValueType = "valueType",
			Locked = true
		};
		var result = _mapper.Map<ConfigurationSetting>(setting);

		result.OrganizationalUnit.ToString().Should().Be(setting.OrganizationalUnit);
		result.Key.Should().Be(setting.Key);
		result.Value.Should().Be(setting.Value);
		result.ValueType.Should().Be(setting.ValueType);
		result.Locked.Should().BeTrue();
	}

	[Fact]
	public void ConfigurationSettingDtoMappingTest()
	{
		var setting = new ConfigurationSetting
		{
			OrganizationalUnit = "OrganizationalUnit",
			Key = "key",
			Value = "value",
			ValueType = "valueType",
			Locked = true
		};
		var result = _mapper.Map<ConfigurationSettingDataModel>(setting);

		result.OrganizationalUnit.Should().Be(setting.OrganizationalUnit);
		result.Key.Should().Be(setting.Key);
		result.Value.Should().Be(setting.Value);
		result.ValueType.Should().Be(setting.ValueType);
		result.Locked.Should().BeTrue();
	}
}
