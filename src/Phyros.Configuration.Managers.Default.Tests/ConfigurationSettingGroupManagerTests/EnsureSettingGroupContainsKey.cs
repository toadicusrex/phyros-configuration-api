using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Phyros.ConfigurationSettings.Infrastructure;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Phyros.Configuration.Managers.Default.Tests.ConfigurationSettingGroupManagerTests;
public class EnsureSettingGroupContainsKey
{
	[Theory]
	// simple testing using the root "Phyros" node
	[InlineData("Phyros", "groupName", "key", "key")]
	// simple testing using the root empty node
	[InlineData("", "groupName", "key", "key")]
	// simple test using a child org unit 
	[InlineData("SomeClient", "groupName", "key", "key")]
	// the requesting org unit is the root; we're asking for a child key specifically, so we need that qualifier in the key.
	[InlineData("Phyros", "groupName", "someclient|key", "someclient|key")]
	// the requesting org unit is the root, we're asking for a child unit value and that should be a duplicate key (but one has the client qualifier, one does not)
	[InlineData("Phyros", "groupName", "someclient|Value1", "someclient|Value1")]
	// the requested key is the root; in this case, we will get the parent value by inheritance (in this case, the Phyros node), not by a key qualifier
	[InlineData("SomeClient", "groupName", "Phyros|key", "key")]
	// the requested key is the root; in this case, we will get the parent value by inheritance (in this case, the Phyros "empty" node), not by a key qualifier
	[InlineData("SomeClient", "groupName", "|key", "key")]
	// the key doesn't need to have the org unit qualifier though it exists, because it matches the requesting requestingOrganizationalUnitString
	[InlineData("SomeClient", "groupName", "someclient|key", "key")] 
	public async Task EnsureSettingGroupContainsKey_is_successful(string requestingOrganizationalUnitString, string groupName, string keyName, string expectedAddedGroupKey)
	{
		// arrange
		var finalGroupList = new List<string>();
		var settingGroupRepository = Substitute.For<IConfigurationSettingGroupRepository>();
		settingGroupRepository.GetSettingGroup(groupName).Returns(new List<string>() { "Value1", "Value2", });
		settingGroupRepository.When(x => x.SaveGroup(Arg.Any<string>(), Arg.Any<List<string>>()))
			.Do(x => finalGroupList = x.ArgAt<List<string>>(1));
		var settingRepository = Substitute.For<IConfigurationSettingRepository>();

		// act
		var classUnderTest = new ConfigurationSettingGroupManager(settingRepository, settingGroupRepository);
		await classUnderTest.EnsureSettingGroupContainsKey(requestingOrganizationalUnitString, groupName, keyName);

		// assert
		await settingGroupRepository.Received(1).GetSettingGroup(groupName);
		await settingGroupRepository.Received(1).SaveGroup(groupName, Arg.Is<List<string>>(x => x.Contains(expectedAddedGroupKey)));
		finalGroupList.Should().HaveCount(3);
	}
}
