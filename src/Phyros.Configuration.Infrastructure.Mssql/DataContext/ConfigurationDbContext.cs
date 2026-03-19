using Microsoft.EntityFrameworkCore;

namespace Phyros.Configuration.Infrastructure.Mssql.DataContext;

public class ConfigurationDbContext : DbContext
{
	protected ConfigurationDbContext() { }
	public ConfigurationDbContext(DbContextOptions options) : base(options) { }

	public DbSet<ConfigurationSettingDataModel> ConfigurationSettings { get; set; }

	public DbSet<ConfigurationSettingGroupDataModel> ConfigurationSettingsGroups { get; set; }

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<ConfigurationSettingDataModel>(entity =>
		{
			entity.ToTable("Setting", "Configuration");
			entity.HasKey(x => x.ConfigurationSettingId);
			entity.HasIndex(x => new { x.OrganizationalUnit, x.Key }).IsUnique(true);
			entity.Property("Key").IsRequired(true);
			entity.Property("Value").IsRequired(true);
			entity.Property("OrganizationalUnit").IsRequired(true);
		});
		modelBuilder.Entity<ConfigurationSettingGroupDataModel>(entity =>
		{
			entity.ToTable("SettingGroup", "Configuration");
			entity.HasKey(x => x.GroupName);
			entity.Property(nameof(ConfigurationSettingGroupDataModel.GroupName)).IsRequired(true).HasMaxLength(100);
			entity.Property(nameof(ConfigurationSettingGroupDataModel.KeysAsJson)).IsRequired(true).HasMaxLength(8000);
		});
		base.OnModelCreating(modelBuilder);
	}
}
