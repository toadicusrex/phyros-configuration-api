namespace Phyros.Configuration.Infrastructure.Mssql.ClientDb.FeatureToggles;

public class ClientFeatureToggle
{
	public string FeatureName { get; set; } = null!;
	public bool Enabled { get; set; }
}
