using Microsoft.EntityFrameworkCore;

namespace Phyros.ConfigurationSettings.Infrastructure.TenancyDatabase.ServiceBus;

public class ServiceBusConfigurationDbContext(DbContextOptions<ServiceBusConfigurationDbContext> options)
	: DbContext(options);
