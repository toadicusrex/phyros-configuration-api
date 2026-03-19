using Phyros.Diagnostics;
using Phyros.Diagnostics.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Phyros.Configuration.ApplicationCore;

public class ConfigurationsDbDatabaseDiagnosticsProvider : IDiagnosticsProvider
{
	private readonly IConfiguration _configuration;

	public ConfigurationsDbDatabaseDiagnosticsProvider(IConfiguration configuration)
	{
		_configuration = configuration;
	}
	public async Task<IEnumerable<SystemResult>> PerformSystemTestAsync(string? organizationalUnit = null)
	{
		var functionResult = new FunctionResult
		{
			Name = "Connection Test"
		};

		try
		{
			using (var connection = new SqlConnection(_configuration.GetConnectionString(ApplicationComposition.ConfigurationsDbConnectionStringName)))
			{
				await connection.OpenAsync();
				functionResult.Successful = true;
			}
		}
		catch (Exception ex)
		{
			functionResult.Successful = false;
			functionResult.Result = ex.Message;
		}

		return new List<SystemResult>
		{
			new SystemResult
			{
				ApplicationName = "Application Core",
				DependencyName = "Configuration Db Connection",
				FunctionResults = new List<FunctionResult>
				{
					functionResult
				}
			}
		};
	}
}