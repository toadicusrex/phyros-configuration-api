using Microsoft.EntityFrameworkCore;

namespace Phyros.Tenancy.Infrastructure.Mssql.DataContext;

public class TenancyDbContext : DbContext
{
	protected TenancyDbContext() { }
	public TenancyDbContext(DbContextOptions options) : base(options) { }

	public virtual DbSet<PhyrosClientDataModel> Clients { get; set; }
}
