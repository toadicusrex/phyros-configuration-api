using System.Net.Http.Json;
using Phyros.Configuration.Api.Dtos.Configurations;
using Ardalis.HttpClientTestExtensions;
using FluentAssertions;
using Xunit;

namespace Phyros.Configuration.Api.Tests.FunctionalTests.Configuration;

public class SaveSetting(CustomWebApplicationFactory<Program> factory) : IClassFixture<CustomWebApplicationFactory<Program>>
{
	private readonly HttpClient _client = factory.CreateClient();

	[Fact]
	public async Task CreatesANewSettingGivenANewKey()
	{
		string organizationalUnitString = "Phyros";
		string key = Guid.NewGuid().ToString();
		string value = Guid.NewGuid().ToString();

		var data = new
		{
			value,
			valueType = "string",
			locked = false
		};
		var jsonContent = JsonContent.Create(data);

		string route = $"/configuration/{organizationalUnitString}/{key}";
		var response = await _client.PutAsync(route, jsonContent);
		response.EnsureSuccessStatusCode();

		// fetch the setting and verify it was saved
		var result = await _client.GetAndDeserializeAsync<ConfigurationSettingWithOrganizationalUnitDto>(route);

		result.Should().NotBeNull();
		result.Value.Should().Be(value);
		result.Locked.Should().BeFalse();
	}

	[Fact]
	public async Task UpdatesAnExistingSettingGivenANewValue()
	{
		string organizationalUnitString = "Phyros";
		string key = Guid.NewGuid().ToString();
		string value = Guid.NewGuid().ToString();

		var data = new
		{
			value,
			valueType = "string",
			locked = false
		};
		var jsonContent = JsonContent.Create(data);

		string route = $"/configuration/{organizationalUnitString}/{key}";
		var response = await _client.PutAsync(route, jsonContent);
		response.EnsureSuccessStatusCode();

		// change the value to a new value
		string newValue = Guid.NewGuid().ToString();
		var newData = new
		{
			value = newValue,
			valueType = "string",
			locked = true
		};
		var newJsonContent = JsonContent.Create(newData);

		var secondResponse = await _client.PutAsync(route, newJsonContent);
		secondResponse.EnsureSuccessStatusCode();

		// fetch the setting and verify it was saved
		var result = await _client.GetAndDeserializeAsync<ConfigurationSettingWithOrganizationalUnitDto>(route);

		result.Should().NotBeNull();
		result.Value.Should().Be(newValue);
		result.Locked.Should().BeTrue();
	}

}

