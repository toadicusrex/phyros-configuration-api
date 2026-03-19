using Phyros.Configuration.Managers;
using Phyros.Configuration.Models.ConfigurationSettings;
using Ardalis.HttpClientTestExtensions;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Phyros.Configuration.Api.Tests.FunctionalTests.Configuration;

public class RetrieveWellKnownKeys(CustomWebApplicationFactory<Program> factory) : IClassFixture<CustomWebApplicationFactory<Program>>
{
	private readonly HttpClient _client = factory.CreateClient();

	[Fact]
	public async Task ReturnsExpectedKeys()
	{
		var result = await _client.GetAndDeserializeAsync<List<string>>($"/configuration/wellknownkeys");

		using var scope = factory.Services.CreateScope();
		var configurationSettingManager = scope.ServiceProvider.GetRequiredService<IConfigurationSettingManager>();
		var expected = await configurationSettingManager.GetKnownKeys();
		result.Should().NotBeNull();
		result.Should().BeEquivalentTo(expected);
	}
}
