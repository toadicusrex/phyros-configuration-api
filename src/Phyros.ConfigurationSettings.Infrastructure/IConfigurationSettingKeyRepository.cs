using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Phyros.ConfigurationSettings.Infrastructure;
public interface IConfigurationSettingKeyRepository
{
	Task<IEnumerable<string>> GetAllKeys();
}
