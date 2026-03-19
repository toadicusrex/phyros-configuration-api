using Phyros.Configuration.Managers;
using Phyros.Configuration.Models.ConfigurationSettings;
using Phyros.Diagnostics;
using Phyros.Diagnostics.Models;
using Microsoft.Data.SqlClient;

namespace Phyros.Configuration.ApplicationCore;

public class TenancyDatabaseDiagnosticsProvider(IConfigurationSettingManager readOnlyConfigurationSettingManager)
	: IDiagnosticsProvider
{
	public async Task<IEnumerable<SystemResult>> PerformSystemTestAsync(string? organizationalUnit = null)
	{
		var functionResult = new FunctionResult
		{
			Name = "Connection Test"
		};

		try
		{
			await using var connection = new SqlConnection((await readOnlyConfigurationSettingManager.GetValue(String.Empty, ConfigurationKeys.TenancyDbConnectionString))!.Value);
			await connection.OpenAsync();
			functionResult.Successful = true;
		}
		catch (Exception ex)
		{
			functionResult.Successful = false;
			functionResult.Result = ex.Message;
		}

		return new List<SystemResult>
		{
			new()
			{
				ApplicationName = "Application Core",
				DependencyName = "Tenancy Database Connection",
				FunctionResults = new List<FunctionResult>
				{
					functionResult
				}
			}
		};
	}
}
