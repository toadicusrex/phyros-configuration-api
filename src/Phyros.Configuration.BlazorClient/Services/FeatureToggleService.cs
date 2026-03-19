using System.Net.Http.Json;
using Phyros.Configuration.BlazorClient.Interfaces;
using Phyros.Configuration.BlazorClient.Models;

namespace Phyros.Configuration.BlazorClient.Services;

public class FeatureToggleService(HttpClient httpClient) : IFeatureToggleService
{
	private readonly HttpClient _httpClient = httpClient;

	public async Task AddNewFeatureToggle(NewFeatureToggleDto newFeatureToggle)
	{
		string OU = FormatOU(newFeatureToggle.OrganizationalUnit);
		await AddOrUpdateToggle(newFeatureToggle.Key, OU, newFeatureToggle.Enabled, newFeatureToggle.Locked);
	}

	public async Task UpdateToggle(string toggleKey, FeatureToggleWithOrganizationalUnitDto toggle)
	{
		string OU = FormatOU(toggle.OrganizationalUnit);
		await AddOrUpdateToggle(toggleKey, OU, toggle.Enabled, toggle.Locked);
	}

	private async Task AddOrUpdateToggle(string key, string OU, bool enabled, bool locked)
	{
		var path = $"/featuretoggle/{OU}/{key}";
		var json = new { Enabled = enabled, Locked = locked };
		var jsonContent = JsonContent.Create(json);
		await _httpClient.PutAsJsonAsync(path, json);
	}

	public async Task<FeatureToggleTreeNodeDto> GetFeatureToggleTree(string orgUnit = "")
	{
		string path = "/featuretoggle/tree";
		if (!string.IsNullOrEmpty(orgUnit))
		{
			orgUnit = orgUnit.Replace("/", "."); 
			path = $"/featuretoggle/tree/{orgUnit}";
		}
		var result = await _httpClient.GetFromJsonAsync<FeatureToggleTreeNodeDto>(path);
		return result;
	}

	public string FormatOU(string OU) => OU.Length == 0 ? "Phyros" : OU;

}
