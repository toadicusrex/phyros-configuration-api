using Microsoft.EntityFrameworkCore;

namespace Phyros.ConfigurationSettings.Infrastructure.ClientDb.Configuration.DataContext;

public class ClientDbConfigurationDataContext(DbContextOptions<ClientDbConfigurationDataContext> options)
	: DbContext(options)
{
	public virtual DbSet<ClientDbConfigurationDataModel> ConfigurationValues { get; set; }
}
