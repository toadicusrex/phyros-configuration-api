using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Phyros.Configuration.Infrastructure.Mssql.FeatureToggleDataStore.DataContext;

internal class ConfigurationDbContextDesignTimeFactory : IDesignTimeDbContextFactory<FeatureToggleDataContext>
{
	/// <summary>
	/// Use the following flag to inject your own connection string when creating migrations
	/// Update-Database -Args 'Data Source=localhost;Initial Catalog=Configuration;Persist Security Info=True;User ID=username_goeshere;Password=password_goeshere' -Context ConfigurationDbContext
	/// </summary>
	/// <param name="args"></param>
	/// <returns></returns>
	public FeatureToggleDataContext CreateDbContext(string[] args)
	{
		var connectionString = string.Join(" ", args);
		Console.WriteLine(connectionString);
		var options = new DbContextOptionsBuilder<FeatureToggleDataContext>()
			.UseSqlServer(connectionString)
			.Options;

		return new FeatureToggleDataContext(options);
	}
}
