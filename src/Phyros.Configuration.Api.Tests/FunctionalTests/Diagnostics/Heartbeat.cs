using FluentAssertions;
using Xunit;

namespace Phyros.Configuration.Api.Tests.FunctionalTests.Diagnostics;
public class Heartbeat(CustomWebApplicationFactory<Program> factory) : IClassFixture<CustomWebApplicationFactory<Program>>
{
	private readonly HttpClient _client = factory.CreateClient();

	[Fact]
	public async Task ReturnsServiceIsActive()
	{
		var response = await _client.GetAsync("/diagnostics/heartbeat");
		response.EnsureSuccessStatusCode(); // Status Code 200-299
		var resultAsString = await response.Content.ReadAsStringAsync();

		resultAsString.Should().Be("Service is active.");
	}
}

