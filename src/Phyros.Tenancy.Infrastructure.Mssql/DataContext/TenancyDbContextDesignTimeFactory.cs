using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Phyros.Tenancy.Infrastructure.Mssql.DataContext;
internal class TenancyDbContextDesignTimeFactory : IDesignTimeDbContextFactory<TenancyDbContext>
{
	/// <summary>
	/// Use the following flag to inject your own connection string when creating migrations
	/// Update-Database -Args 'Data Source=localhost;Initial Catalog=Configuration;Persist Security Info=True;User ID=username_goeshere;Password=password_goeshere' -Context TenancyDbContext
	/// </summary>
	/// <param name="args"></param>
	/// <returns></returns>
	public TenancyDbContext CreateDbContext(string[] args)
	{
		var connectionString = string.Join(" ", args);
		Console.WriteLine(connectionString);
		var options = new DbContextOptionsBuilder<TenancyDbContext>()
			.UseSqlServer(connectionString)
			.Options;

		return new TenancyDbContext(options);
	}
}
