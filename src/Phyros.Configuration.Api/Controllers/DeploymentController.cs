using Phyros.Configuration.Api.Dtos.Deployments;
using Phyros.Configuration.Managers;
using Phyros.Configuration.Managers.Default;
using Phyros.Configuration.Utilities;
using Phyros.OrganizationalUnits;
using Ardalis.GuardClauses;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace Phyros.Configuration.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class DeploymentController : ControllerBase
{
	private readonly IDeploymentAdviceManager _deploymentAdviceManager;
	private readonly IMapper _mapper;
	public DeploymentController(IDeploymentAdviceManager deploymentAdviceManager, IMapper mapper)
	{
		_deploymentAdviceManager = deploymentAdviceManager;
		_mapper = mapper;
	}

	/// <summary>Gets monolith deployment advice for a specific organizational unit.</summary>
	/// <param name="organizationalUnitString">The organizational unit string.</param>
	/// <returns>
	///   <br />
	/// </returns>
	[HttpGet("{organizationalUnitString}")]
	public async Task<IActionResult> GetDeploymentAdvice(string organizationalUnitString)
	{
		var organizationalUnit = OrganizationalUnit.Parse(organizationalUnitString);
		var result = await _deploymentAdviceManager.Get(organizationalUnit);
		if (result == null)
		{
			return NotFound();
		}
		return Ok(_mapper.Map<MonolithDeploymentAdviceDto>(result));
	}

	/// <summary>Gets monolith deployment advice for all organizational units by status.</summary>
	/// <param name="statusName">Name of the status.</param>
	/// <returns>
	///   <br />
	/// </returns>
	[HttpGet("status/{statusName}")]
	public async Task<IActionResult> GetDeploymentAdviceByStatus(string statusName)
	{
		var results = await _deploymentAdviceManager.GetByStatus(statusName);
		return Ok(_mapper.Map<MonolithDeploymentAdviceDto[]>(results));
	}

	/// <summary>
	/// Gets monolith deployment advice for all clients based on a requested version number.  For example, if requesting advice for a client whose deployed monolith version is a major upgrade away from the requested version, the advice will contain a major upgrade notice as well as the currently deployed version.
	/// </summary>
	/// <param name="version">The version.</param>
	/// <returns>
	///   <br />
	/// </returns>
	[HttpGet("staged/{version}")]
	public async Task<IActionResult> GetDeploymentAdviceForSpecifiedVersion(string version)
	{
		var results = await _deploymentAdviceManager.GetDeploymentsToUpgradeByVersion(version.GetSemanticVersion());
		return Ok(_mapper.Map<MonolithDeploymentAdviceDto[]>(results));
	}

	/// <summary>Gets monolith deployment advice for one client.</summary>
	/// <param name="organizationalUnitString">The organizational unit string.</param>
	/// <param name="version">The version.</param>
	/// <returns>
	///   <br />
	/// </returns>
	[HttpGet("staged/{organizationalUnitString}/{version}")]
	public async Task<IActionResult> GetDeploymentAdviceForOneClient(string organizationalUnitString, string version)
	{
		var result = await _deploymentAdviceManager.GetClientDeploymentAdvice(organizationalUnitString, version.GetSemanticVersion());
		if (result == null)
		{
			return NotFound();
		}
		return Ok(_mapper.Map<MonolithDeploymentAdviceDto>(result));
	}

	/// <summary>Record a version change for a specific client.</summary>
	/// <param name="organizationalUnitString">The organizational unit string.</param>
	/// <param name="versionUpdate">The version update.</param>
	/// <returns>
	///   <br />
	/// </returns>
	[HttpPut("{organizationalUnitString}")]
	public async Task<IActionResult> UpdateVersion(string organizationalUnitString, [FromBody] AppVersionUpdateDto versionUpdate)
	{
		var update = Guard.Against.Null(versionUpdate);
		var organizationalUnit = OrganizationalUnit.Parse(organizationalUnitString);
		if (String.IsNullOrEmpty(Guard.Against.NullOrEmpty(update.Version)))
		{
			return BadRequest($"Invalid {update.Version}.");
		}
		try
		{
			await _deploymentAdviceManager.Update(organizationalUnit, update.Version.GetSemanticVersion());
			return Ok($"Version updated to {update.Version} for client {organizationalUnit}");
		}
		catch (ArgumentException ex)
		{
			return BadRequest(ex.Message);
		}
	}
}
