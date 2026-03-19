using Microsoft.EntityFrameworkCore;

namespace Phyros.Deployments.Infrastructure.Mssql.DataContext;

public class DeploymentDbContext : DbContext
{
	protected DeploymentDbContext() { }
	public DeploymentDbContext(DbContextOptions options) : base(options) { }

	public DbSet<MonolithDeploymentRecordDataModel> MonolithDeploymentRecords { get; set; }

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<MonolithDeploymentRecordDataModel>(entity =>
		{
			entity.ToTable("DeploymentRecord", "MonolithDeployment");
			entity.Property(x => x.MonolithDeploymentRecordId)
				.HasColumnName("DeploymentRecordId");

			entity.HasKey(x => x.MonolithDeploymentRecordId);
			entity.HasIndex(x => x.OrganizationalUnit);
			entity.HasIndex(x => new { x.OrganizationalUnit, x.TimeStampUtc });
		});
		base.OnModelCreating(modelBuilder);
	}
}
