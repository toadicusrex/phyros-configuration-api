using Phyros.Configuration.Api.Dtos.ClientInformation;
using Phyros.Configuration.Managers;
using Phyros.Configuration.Managers.Default;
using Phyros.Logging;
using Phyros.OrganizationalUnits;
using Phyros.Tenancy.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Phyros.Configuration.Api.Controllers;

[Route("[controller]")]
public class TenancyInformationController : ControllerBase
{
	private readonly ITenancyInformationManager _tenancyInformationManager;
	private readonly ITenancyConnectionStringBuilder _connectionStringBuilder;
	private readonly ILogWriter _logWriter;

	public TenancyInformationController(ITenancyInformationManager tenancyInformationManager,
																		 ITenancyConnectionStringBuilder connectionStringBuilder,
																		 ILogWriter logWriter)
	{
		_tenancyInformationManager = tenancyInformationManager;
		_connectionStringBuilder = connectionStringBuilder;
		_logWriter = logWriter;
	}

	[HttpGet]
	[Route("connectionstring/{organizationalUnitString}")]
	public async Task<IActionResult> GetDatabase(string organizationalUnitString)
	{
		var organizationalUnit = OrganizationalUnit.Parse(organizationalUnitString);

		var result = await _tenancyInformationManager.GetClientInformation(organizationalUnit);
		if (result == null)
		{
			return NotFound();
		}
		return Ok(await _connectionStringBuilder.BuildConnectionString(result));
	}

	[HttpGet]
	[Route("status/{organizationalUnitString}")]
	public async Task<IActionResult> GetStatus(string organizationalUnitString)
	{
		var organizationalUnit = OrganizationalUnit.Parse(organizationalUnitString);

		var result = await _tenancyInformationManager.GetClientInformation(organizationalUnit);
		if (result == null)
		{
			return NotFound();
		}
		return Ok(result.IsActive ? "Active" : "Inactive");
	}

	[HttpGet]
	[Route("active")]
	public async Task<IActionResult> GetActiveClients()
	{
		var queryResult = await _tenancyInformationManager.GetActiveClients();
		return Ok(queryResult.Select(x => x.TenantName).ToArray());
	}

	[HttpGet]
	[Route("info/active")]
	public async Task<IActionResult> GetActiveClientInformation()
	{
		var queryResult = await _tenancyInformationManager.GetActiveClients();
		return Ok(queryResult.Select(x => new ClientInformationDto()
		{
			Name = x.TenantName,
			DatabaseName = x.DatabaseName,
			HostName = x.HostName
		}).ToArray());
	}

	[HttpGet]
	[Route("info/active/{clientName}")]
	public async Task<IActionResult> GetActiveClientInformation(string clientName)
	{
		var queryResult = await _tenancyInformationManager.GetClientInformation(clientName);
		if (queryResult == null)
		{
			return NotFound();
		}
		return Ok(new ClientInformationDto()
		{
			Name = queryResult.TenantName,
			DatabaseName = queryResult.DatabaseName,
			HostName = queryResult.HostName
		});
	}
}
