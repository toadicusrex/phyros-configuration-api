namespace Phyros.Configuration.Infrastructure.Mssql.DataContext;

public class ConfigurationHistoryDataModel
{
	public int ConfigurationChangeId { get; set; }
	public int ConfigurationValueId { get; set; }
	public string Mutation { get; set; }
	public DateTime ChangeDateUtc { get; set; }
	public string ChangeInitiator { get; set; }
}
