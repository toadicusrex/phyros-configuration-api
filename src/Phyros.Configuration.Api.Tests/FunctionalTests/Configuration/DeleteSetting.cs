using System.Net.Http.Json;
using Ardalis.HttpClientTestExtensions;
using Xunit;

namespace Phyros.Configuration.Api.Tests.FunctionalTests.Configuration;

public partial class DeleteSetting(CustomWebApplicationFactory<Program> factory) : IClassFixture<CustomWebApplicationFactory<Program>>
{
	private readonly HttpClient _client = factory.CreateClient();

	[Fact]
	public async Task DeletesAnExistingSettingGivenAValidKey()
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

		var result = await _client.DeleteAndEnsureNoContentAsync(route);
	}

	[Fact]
	public async Task Returns404NotFoundGivenInvalidKey()
	{
		string organizationalUnitString = "invalid";
		string key = Guid.NewGuid().ToString();

		string route = $"/configuration/{organizationalUnitString}/{key}";

		var result = await _client.DeleteAndEnsureNotFoundAsync(route);
	}
}
