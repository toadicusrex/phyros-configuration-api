using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Phyros.Configuration.Models.Tenancy;

namespace Phyros.Tenancy.Infrastructure;
public interface ITenancyConnectionStringBuilder
{
	Task<string> BuildConnectionString(ClientInformation clientInformation);
}
