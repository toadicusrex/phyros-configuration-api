using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Phyros.ConfigurationEvents.Infrastructure;
using Phyros.ConfigurationSettings.Infrastructure;
using Phyros.OrganizationalUnits;
using FluentAssertions;
using MassTransit;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.VisualStudio.TestPlatform.ObjectModel.Client;
using Microsoft.VisualStudio.TestPlatform.Utilities;
using NSubstitute;
using Xunit;
using Xunit.Abstractions;

namespace Phyros.Configuration.Managers.Default.Tests.ConfigurationSettingManagerTests;
public class GetValuesTests
{
	private readonly ITestOutputHelper _testOutputHelper;

	public GetValuesTests(ITestOutputHelper testOutputHelper)
	{
		_testOutputHelper = testOutputHelper;
	}

	[Theory]
	[InlineData("", "value1,value2")]
	[InlineData("", "value1,development|value2")]
	public async Task GetValues_should_calculate_successfully(string requestingOrganizationalUnitString, string csvKeyNames)
	{
		// arrange
		var paramSets = new List<GetValueParams>();
		var requestingOrganizationalUnit = OrganizationalUnit.Parse(requestingOrganizationalUnitString);
		var keyNames = csvKeyNames.Split(',');
		var configurationSettingRepository = Substitute.For<IConfigurationSettingRepository>();
		configurationSettingRepository.When(x => x.Read(Arg.Any<OrganizationalUnit>(), Arg.Any<string>()))
			.Do(callInfo =>
			{
				paramSets.Add(new GetValueParams()
				{
					OrganizationalUnit = callInfo.ArgAt<OrganizationalUnit>(0),
					KeyName = callInfo.ArgAt<string>(1)
				});
			});
		var settingGroupRepository = Substitute.For<IConfigurationSettingGroupRepository>();
		var domainEventPublisher = Substitute.For<IDomainEventPublisher>();
		var configurationSettingKeyRepository = Substitute.For<IConfigurationSettingKeyRepository>();
		var configurationMap = Substitute.For<IConfigurationMap>();
		var chainedConfigurationSettingContainer = new ChainedConfigurationSettingContainer();
		
		// act
		var classUnderTest = new ConfigurationSettingManager(configurationSettingRepository, settingGroupRepository, domainEventPublisher, configurationSettingKeyRepository, configurationMap, chainedConfigurationSettingContainer);
		var results = (await classUnderTest.GetValues(requestingOrganizationalUnit, keyNames)).ToList();

		// assert
		foreach (var key in keyNames)
		{
			var split = key.Split('|');
			var isComposite = split.Length == 2;
			var expectedKeyName = isComposite ? split[1] : split[0];
			var expectedOrganizationalUnit = isComposite ? OrganizationalUnit.Parse(split[0]) : requestingOrganizationalUnit;
			_testOutputHelper.WriteLine($"Requesting OU: '{requestingOrganizationalUnit}', Key: '{key}', PassedKeyName: '{expectedKeyName}', Passed OU: '{expectedOrganizationalUnit}'");
			paramSets.Any(x => x.OrganizationalUnit.Equals(expectedOrganizationalUnit) && x.KeyName == expectedKeyName).Should().BeTrue();
		}
	}

	public class GetValueParams
	{
		public OrganizationalUnit OrganizationalUnit { get; set; } = null!;
		public string KeyName { get; set; } = null!;
	}
}

