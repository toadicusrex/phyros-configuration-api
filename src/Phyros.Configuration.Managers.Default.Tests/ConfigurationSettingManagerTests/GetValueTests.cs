using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Phyros.Configuration.Models.ConfigurationSettings;
using Phyros.ConfigurationEvents.Infrastructure;
using Phyros.ConfigurationSettings.Infrastructure;
using Phyros.OrganizationalUnits;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Phyros.Configuration.Managers.Default.Tests.ConfigurationSettingManagerTests;
public class GetValueTests
{
	private List<ConfigurationSetting> MockSettings => new List<ConfigurationSetting>()
	{
		new ConfigurationSetting()
		{
			Key = "Key1",
			Locked = true,
			OrganizationalUnit = "",
			Value = "Value1",
			ValueType = "string"
		}
	};
	
	[Theory]
	// simple keys
	[InlineData("", "Key1", "", "Key1")]
	[InlineData("development", "Key1", "development", "Key1")]
	// composite keys
	//     in the following, the requested org-unit composite key isn't a descendant of the requested organizational unit
	[InlineData("development", "|Key1", "development", "Key1")]
	[InlineData("development", "other|Key1", "development", "Key1")]
	//     in the following, the requested org-unit composite key is the same as the requesting organizational unit, all root (in this case)
	[InlineData("", "|Key1", "", "Key1")]
	[InlineData("", "Phyros|Key1", "Phyros", "Key1")]
	[InlineData("", "Phyros|Key1", "", "Key1")]
	[InlineData("", "|Key1", "Phyros", "Key1")]
	//     in the following, the requested org-unit composite key is the same as the requesting organizational unit
	[InlineData("development", "development|Key1", "development", "Key1")]
	[InlineData("development.child", "Key1", "development.child", "Key1")]
	//     in the following, the requested org-unit composite key is a child of the requesting organizational unit
	[InlineData("development", "development.child|Key1", "development.child", "Key1")]
	public async Task GetValue_should_retrieve_values_correctly(string requestingOrganizationalUnitString, string key, string expectedPassedOrganizationalUnitString, string expectedPassedKeyNam)
	{
		// arrange
		var requestingOrganizationalUnit = OrganizationalUnit.Parse(requestingOrganizationalUnitString);
		var expectedPassedOrganizationalUnit = OrganizationalUnit.Parse(expectedPassedOrganizationalUnitString);
		var configurationSettingRepository = Substitute.For<IConfigurationSettingRepository>();
		
		// the following two are variables we will set when the configuration setting repository is called 
		OrganizationalUnit? passedOrgUnit = null;
		string? passedKeyName = null;
		configurationSettingRepository.When(x => x.Read(Arg.Any<OrganizationalUnit>(), Arg.Any<string>()))
			.Do(callInfo =>
			{
				passedOrgUnit = callInfo.ArgAt<OrganizationalUnit>(0);
				passedKeyName = callInfo.ArgAt<string>(1);
			});
		var settingGroupRepository = Substitute.For<IConfigurationSettingGroupRepository>();
		var domainEventPublisher = Substitute.For<IDomainEventPublisher>();
		var configurationSettingKeyRepository = Substitute.For<IConfigurationSettingKeyRepository>();
		var configurationMap = Substitute.For<IConfigurationMap>();
		var chainedConfigurationSettingContainer = new ChainedConfigurationSettingContainer();

		// act
		var classUnderTest = new ConfigurationSettingManager(configurationSettingRepository, settingGroupRepository,domainEventPublisher, configurationSettingKeyRepository, configurationMap, chainedConfigurationSettingContainer);
		var result = await classUnderTest.GetValue(requestingOrganizationalUnit, key);

		// assert
		passedOrgUnit!.Equals(expectedPassedOrganizationalUnit).Should().BeTrue();
		passedKeyName!.Equals(expectedPassedKeyNam).Should().BeTrue();
	}

	[Fact]
	public async Task GetValue_throw_format_exception_with_multiple_pipes()
	{
		// arrange
		var requestingOrganizationalUnit = OrganizationalUnit.Parse("");
		var configurationSettingRepository = Substitute.For<IConfigurationSettingRepository>();
		configurationSettingRepository.Read(Arg.Any<OrganizationalUnit>(), Arg.Any<string>()).Returns(callInfo => MockSettings.First());
		var settingGroupRepository = Substitute.For<IConfigurationSettingGroupRepository>();
		var domainEventPublisher = Substitute.For<IDomainEventPublisher>();
		var configurationSettingKeyRepository = Substitute.For<IConfigurationSettingKeyRepository>();
		var configurationMap = Substitute.For<IConfigurationMap>();
		var chainedConfigurationSettingContainer = new ChainedConfigurationSettingContainer();

		// act
		var classUnderTest = new ConfigurationSettingManager(configurationSettingRepository, settingGroupRepository, domainEventPublisher, configurationSettingKeyRepository, configurationMap, chainedConfigurationSettingContainer);
		await Assert.ThrowsAsync<FormatException>(async () => await classUnderTest.GetValue(requestingOrganizationalUnit, "asdf|asdf|asdf"));
	}
}
