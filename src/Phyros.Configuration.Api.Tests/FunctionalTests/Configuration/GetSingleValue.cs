using Phyros.Configuration.Api.Dtos.Configurations;
using Ardalis.HttpClientTestExtensions;
using FluentAssertions;
using Xunit;

namespace Phyros.Configuration.Api.Tests.FunctionalTests.Configuration;

public class GetSingleValue(CustomWebApplicationFactory<Program> factory) : IClassFixture<CustomWebApplicationFactory<Program>>
{
	private readonly HttpClient _client = factory.CreateClient();

	[Fact]
	public async Task ReturnsEmptyListForInvalidOrganizationString()
	{
		string organizationalUnitString = "invalid";
		string key = "key";
		var result = await _client.GetAndDeserializeAsync<ConfigurationSettingWithOrganizationalUnitDto>($"/configuration/{organizationalUnitString}/{key}");

		result.Should().NotBeNull();
		result.Value.Should().BeNull();
	}

	[Fact]
	public async Task ReturnsExpectedValueForExistingKeyAndOrg()
	{
		string organizationalUnitString = Constants.TestOrganization;
		string key = Constants.TestKey;
		var result = await _client.GetAndDeserializeAsync<ConfigurationSettingWithOrganizationalUnitDto>($"/configuration/{organizationalUnitString}/{key}");

		result.Should().NotBeNull();
		result.Value.Should().Be(Constants.TestValue);
	}
}
