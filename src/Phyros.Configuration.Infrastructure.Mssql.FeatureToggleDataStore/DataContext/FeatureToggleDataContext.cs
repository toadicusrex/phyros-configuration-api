using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Phyros.Configuration.Infrastructure.Mssql.FeatureToggleDataStore.DataContext;
public class FeatureToggleDataContext : DbContext
{
	public FeatureToggleDataContext(DbContextOptions<FeatureToggleDataContext> options) : base(options){}

	public DbSet<FeatureToggleDataModel> FeatureToggles { get; set; }
}
