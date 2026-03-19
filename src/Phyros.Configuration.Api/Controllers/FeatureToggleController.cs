using Phyros.Configuration.Api.Dtos.Configurations;
using Phyros.Configuration.Api.Dtos.FeatureToggles;
using Phyros.Configuration.Managers;
using Phyros.FeatureToggles.Models;
using Phyros.OrganizationalUnits;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace Phyros.Configuration.Api.Controllers;

[Route("[controller]")]
public class FeatureToggleController : ControllerBase
{
	private readonly IFeatureToggleManager _featureToggleManager;
	private readonly IMapper _mapper;

	public FeatureToggleController(IFeatureToggleManager featureToggleManager, IMapper mapper)
	{
		_featureToggleManager = featureToggleManager;
		_mapper = mapper;
	}

	/// <summary>Retrieves the feature toggle tree for the Phyros node (includes all feature toggles for all clients).</summary>
	/// <returns>
	///   <br />
	/// </returns>
	[HttpGet]
	[Route("tree")]
	public async Task<IActionResult> RetrieveFeatureToggleTree()
	{
		var result = await _featureToggleManager.GetTree(String.Empty); // Phyros node of the org tree
		var dto = _mapper.Map<FeatureToggleTreeNodeDto>(result);
		return Ok(dto);
	}

	/// <summary>Retrieves the feature toggle tree for a specific client.</summary>
	/// <param name="organizationalUnitString">The organizational unit string.</param>
	/// <returns>
	///   <br />
	/// </returns>
	[HttpGet]
	[Route("tree/{organizationalUnitString}")]
	public async Task<IActionResult> RetrieveFeatureToggleTree(string organizationalUnitString)
	{
		var result = await _featureToggleManager.GetTree(organizationalUnitString);
		var dto = _mapper.Map<FeatureToggleTreeNodeDto>(result);
		return Ok(dto);
	}


	/// <summary>Retrieves the value of a single feature toggle.</summary>
	/// <param name="organizationalUnitString">The organizational unit string.</param>
	/// <param name="featureName">Name of the feature.</param>
	/// <returns>
	///   <br />
	/// </returns>
	[HttpGet]
	[Route("{organizationalUnitString}/{featureName}")]
	public async Task<IActionResult> RetrieveSingleValue(string organizationalUnitString, string featureName)
	{
		var organizationalUnit = OrganizationalUnit.Parse(organizationalUnitString);
		var result = await _featureToggleManager.GetFeatureToggleValue(organizationalUnit, featureName!);
		if (result != null)
		{
			return Ok(new FeatureToggleWithOrganizationalUnitDto()
			{
				Enabled = ((SimpleFeatureToggleValueRule)result.ValueRule).Enabled,
				Locked = result.Locked,
				OrganizationalUnit = result.OrganizationalUnit
			});
		}

		return NotFound();
	}

	/// <summary>Saves a feature toggle for a specific client.</summary>
	/// <param name="organizationalUnitString">The organizational unit string.</param>
	/// <param name="featureName">Name of the feature.</param>
	/// <param name="featureToggleDto">The feature toggle dto.</param>
	/// <returns>
	///   <br />
	/// </returns>
	[HttpPut]
	[Route("{organizationalUnitString}/{featureName}")]
	public async Task<IActionResult> SaveToggle(string organizationalUnitString, string featureName, [FromBody] FeatureToggleDto featureToggleDto)
	{
		var organizationalUnit = OrganizationalUnit.Parse(organizationalUnitString);
		var data = new FeatureToggle(featureName, organizationalUnit, new SimpleFeatureToggleValueRule(featureToggleDto.Enabled), featureToggleDto.Locked);
		await _featureToggleManager.SetToggle(data);
		return Ok();
	}

	/// <summary>Deletes a feature toggle for a client.</summary>
	/// <param name="organizationalUnitString">The organizational unit string.</param>
	/// <param name="featureName">Name of the feature.</param>
	/// <returns>
	///   <br />
	/// </returns>
	[HttpDelete]
	[Route("{organizationalUnitString}/{featureName}")]
	public async Task<IActionResult> DeleteToggle(string organizationalUnitString, string featureName)
	{
		var organizationalUnit = OrganizationalUnit.Parse(organizationalUnitString);
		var result = await _featureToggleManager.RemoveFeatureToggle(organizationalUnit, featureName!);
		return Ok(result);
	}

	[HttpPost]
	[Route("massmigration")]
	public async Task<IActionResult> MigrateAllClientFeatureToggles()
	{
		var result = await _featureToggleManager.MigrateAllClientFeatureToggles();
		return Ok(result);
	}

	[HttpPost]
	[Route("migrate/{organizationalUnit}/as/{targetOrganizationalUnit}")]
	public async Task<IActionResult> MigrateClientFeatureToggles(string organizationalUnit, string targetOrganizationalUnit)
	{
		var result = await _featureToggleManager.MigrateClientFeatureToggles(organizationalUnit, targetOrganizationalUnit);
		return Ok(result);
	}

	[HttpPost]
	[Route("migrate/{organizationalUnit}")]
	public async Task<IActionResult> MigrateClientFeatureToggles(string organizationalUnit)
	{
		var result = await _featureToggleManager.MigrateClientFeatureToggles(organizationalUnit, organizationalUnit);
		return Ok(result);
	}
}
