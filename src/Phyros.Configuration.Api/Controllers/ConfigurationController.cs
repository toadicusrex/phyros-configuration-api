using Phyros.Configuration.Api.Dtos.Configurations;
using Phyros.Configuration.Managers;
using Phyros.Configuration.Models.ConfigurationSettings;
using Phyros.OrganizationalUnits;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace Phyros.Configuration.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class ConfigurationController : ControllerBase
{
	private readonly IConfigurationSettingManager _configurationSettingManager;
	private readonly IMapper _mapper;

	public ConfigurationController(IConfigurationSettingManager configurationSettingManager, IMapper mapper)
	{
		_configurationSettingManager = configurationSettingManager;
		_mapper = mapper;
	}

	/// <summary>
	/// Gets a single configuration setting value.
	/// </summary>
	/// <param name="organizationalUnitString"></param>
	/// <param name="key"></param>
	/// <returns>A configuration setting DTO.</returns>
	[HttpGet]
	[Route("{organizationalUnitString}/{key}")]
	public async Task<IActionResult> RetrieveSingleValue(string organizationalUnitString, string key)
	{
		var organizationalUnit = OrganizationalUnit.Parse(organizationalUnitString);
		var result = await _configurationSettingManager.GetValue(organizationalUnit, key!);
		if (result == null)
		{
			return Ok(new ConfigurationSettingWithOrganizationalUnitDto()
			{
				Value = null,
				Key = key,
				ValueType = null,
				Locked = false,
				OrganizationalUnit = ""
			});
		}
		return Ok(_mapper.Map<ConfigurationSettingWithOrganizationalUnitDto>(result));
	}

	/// <summary>Gets a configuration setting for a specific key.  If a key value is inherited for the requested organizational unit, retrieve the inherited value.</summary>
	/// <param name="organizationalUnitString">The organizational unit string.</param>
	/// <param name="keys">The keys.</param>
	/// <returns>
	///   <br />
	/// </returns>
	[HttpGet, HttpPost] // note that HttpGet with a request body works, but not from Swagger.
	[Route("/configurationlist/{organizationalUnitString}")]
	public async Task<IActionResult> GetSettings(string organizationalUnitString, [FromBody] string[] keys)
	{
		var organizationalUnit = OrganizationalUnit.Parse(organizationalUnitString);
		var result = (await _configurationSettingManager.GetValues(organizationalUnit, keys!)).Where(x => x != null);
		return Ok(result.Select(_mapper.Map<ConfigurationSettingWithOrganizationalUnitDto>));
	}

	/// <summary>
	/// Add or update the value of a key for a given organizational unit.
	/// </summary>
	/// <param name="organizationalUnitString"></param>
	/// <param name="key"></param>
	/// <param name="configurationEntry"></param>
	/// <returns></returns>
	[HttpPut]
	[Route("{organizationalUnitString}/{key}")]
	public async Task<IActionResult> SaveSetting(string organizationalUnitString, string key, [FromBody] ConfigurationSettingDto configurationEntry)
	{
		var organizationalUnit = OrganizationalUnit.Parse(organizationalUnitString);
		var data = _mapper.Map<ConfigurationSetting>(configurationEntry);
		data.OrganizationalUnit = organizationalUnit;
		data.Key = key;
		await _configurationSettingManager.SetValue(data);
		return Ok();
	}

	/// <summary>
	/// Delete a configuration setting for a given organizational unit and key.
	/// </summary>
	/// <param name="organizationalUnitString"></param>
	/// <param name="key"></param>
	/// <returns></returns>
	[HttpDelete]
	[Route("{organizationalUnitString}/{key}")]
	public async Task<IActionResult> DeleteSetting(string organizationalUnitString, string key)
	{
		var organizationalUnit = OrganizationalUnit.Parse(organizationalUnitString);

		var result = await _configurationSettingManager.RemoveValue(organizationalUnit, key!);
		if(!result)
		{
			return NotFound();
		}
		return NoContent();
	}

	/// <summary>
	/// Get all configuration settings for a given organizational unit and group.
	/// </summary>
	/// <param name="organizationalUnitString"></param>
	/// <param name="groupName"></param>
	/// <returns></returns>
	[HttpGet]
	[Route("{organizationalUnitString}/group/{groupName}")]
	public async Task<IActionResult> RetrieveGroupValues(string organizationalUnitString, string groupName)
	{
		var organizationalUnit = OrganizationalUnit.Parse(organizationalUnitString);
		var result = await _configurationSettingManager.GetGroupValues(organizationalUnit, groupName!) ?? [];
		await _configurationSettingManager.PruneSettingGroup(groupName, organizationalUnit, result);
		return Ok(result.Select(_mapper.Map<ConfigurationSettingWithOrganizationalUnitDto>));
	}

	/// <summary>Retrieves all well known keys within a configuration database (i.e. for which there are records).</summary>
	/// <returns>
	///   <br />
	/// </returns>
	[HttpGet]
	[Route("wellknownkeys")]
	public async Task<IActionResult> RetrieveWellKnownKeys()
	{
		var wellKnownKeys = await _configurationSettingManager.GetKnownKeys();
		return Ok(wellKnownKeys);
	}
}
