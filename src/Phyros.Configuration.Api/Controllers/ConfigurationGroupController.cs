using Phyros.Configuration.Api.Dtos.Configurations;
using Phyros.Configuration.Managers;
using Phyros.Configuration.Models.ConfigurationSettings;
using Phyros.Configuration.Models.Exceptions;
using Phyros.OrganizationalUnits;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace Phyros.Configuration.Api.Controllers;

public class ConfigurationGroupController : ControllerBase
{
	private readonly IConfigurationSettingGroupManager _configurationSettingGroupManager;
	private readonly IConfigurationSettingManager _configurationSettingManager;
	private readonly IMapper _mapper;

	public ConfigurationGroupController(IConfigurationSettingGroupManager configurationSettingGroupManager, IConfigurationSettingManager configurationSettingManager, IMapper mapper)
	{
		_configurationSettingGroupManager = configurationSettingGroupManager;
		_configurationSettingManager = configurationSettingManager;
		_mapper = mapper;
	}
	
	[HttpGet]
	[Route("/configurationgroup/{organizationalUnitString}/{groupName}")]
	public async Task<IActionResult> GetSettingGroup(string organizationalUnitString, string groupName)
	{
		var organizationalUnit = OrganizationalUnit.Parse(organizationalUnitString);
		var result = await _configurationSettingGroupManager.GetSettingGroup(groupName!);
		if (result == null)
		{
			return NotFound();
		}
		return Ok(result);
	}

	[HttpPut]
	[Route("/configurationgroup/{organizationalUnitString}/{groupName}")]
	public async Task<IActionResult> SaveSettingGroup(string organizationalUnitString, string groupName, [FromBody] List<string> keyNames)
	{
		var organizationalUnit = OrganizationalUnit.Parse(organizationalUnitString);
		await _configurationSettingGroupManager.SaveSettingGroup(groupName, keyNames);
		return Ok();
	}

	[HttpDelete]
	[Route("/configurationgroup/{organizationalUnitString}/{groupName}")]
	public async Task<IActionResult> DeleteSettingGroup(string organizationalUnitString, string groupName)
	{
		var organizationalUnit = OrganizationalUnit.Parse(organizationalUnitString);
		var result = await _configurationSettingGroupManager.RemoveSettingGroup(groupName!);
		return Ok(result);
	}

	[HttpPost]
	[Route("/configurationgroup/{organizationalUnitString}/{groupName}/add/{key}")]
	public async Task<IActionResult> RetrieveSingleValueAndAddToSettingGroup(string organizationalUnitString, string groupName, string key)
	{
		var requestingOrganizationalUnit = OrganizationalUnit.Parse(organizationalUnitString);
		
		if (!ConfigurationKeys.WellKnownKeys.Contains(key) && !(await _configurationSettingManager.CheckKeyExistence(key)))
		{
			return BadRequest($"No configuration key exists for the requested name '{key}'.  At least one configuration value must have previously been set for that key.");
		}
		var result = await _configurationSettingManager.GetValue(requestingOrganizationalUnit, key!);
		if (result == null)
		{
			return NotFound();
		}
		await _configurationSettingGroupManager.EnsureSettingGroupContainsKey(requestingOrganizationalUnit, groupName, key);
		return Ok(_mapper.Map<ConfigurationSettingWithOrganizationalUnitDto>(result));
	}
}

