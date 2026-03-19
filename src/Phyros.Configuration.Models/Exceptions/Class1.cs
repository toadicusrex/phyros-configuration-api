using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Phyros.Configuration.Models.Exceptions;
public static class ExceptionConstants
{

	public const string InvalidConfigurationKeyFormat = "The key is a possible composite value.  If it is a simple value without a pipe, the key is not org unit specific.  If there is a pipe, the first element (preceding the pipe) is an organizational unit, and the second element becomes the simple key name.";
}
