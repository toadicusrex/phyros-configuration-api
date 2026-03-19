using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Phyros.Configuration.Models.ConfigurationSettings;
using Phyros.Configuration.Models.Tenancy;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Phyros.Tenancy.Infrastructure.Mssql;
public class TenancyConnectionStringBuilder : ITenancyConnectionStringBuilder
{
	private readonly IConfiguration _configuration;

	public TenancyConnectionStringBuilder(IConfiguration configuration)
	{
		_configuration = configuration;
	}
	public Task<string> BuildConnectionString(ClientInformation clientInformation)
	{
		var connectionString = _configuration.GetConnectionString(ConfigurationKeys.TenancyDbConnectionString);
		var connectionStringBuilder = new SqlConnectionStringBuilder(connectionString)
		{
			InitialCatalog = clientInformation.DatabaseName, 
			DataSource = clientInformation.DatabaseServer, 
			UserID = clientInformation.DatabaseUserName,
			Password = clientInformation.DatabasePassword
		};
		return Task.FromResult(connectionStringBuilder.ConnectionString);
	}
}
