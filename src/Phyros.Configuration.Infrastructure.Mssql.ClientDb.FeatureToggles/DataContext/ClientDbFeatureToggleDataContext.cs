using Microsoft.EntityFrameworkCore;

namespace Phyros.Configuration.Infrastructure.Mssql.ClientDb.FeatureToggles.DataContext;

public class ClientDbFeatureToggleDataContext(DbContextOptions<ClientDbFeatureToggleDataContext> options)
	: DbContext(options)
{
	public virtual DbSet<ClientDbFeatureToggleDataModel> FeatureToggles { get; set; }
}
