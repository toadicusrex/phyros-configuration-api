using Microsoft.EntityFrameworkCore;

namespace Phyros.ConfigurationSettings.Infrastructure.ClientDb.CommonConfiguration.DataContext;

public class ClientDbCommonConfigurationDataContext(DbContextOptions<ClientDbCommonConfigurationDataContext> options)
	: DbContext(options)
{
	public virtual DbSet<CommonConfigurationDataModel> Configurations { get; set; }
	public virtual DbSet<CommonGatewayProcessorDataModel> GatewayProcessors { get; set; }
	public virtual DbSet<CommonLanguageDataModel> Languages { get; set; }
	public virtual DbSet<CommonLocalizationDataModel> Localization { get; set; }
}
