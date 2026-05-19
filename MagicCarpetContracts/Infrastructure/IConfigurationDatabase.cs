using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MagicCarpetContracts.Infrastructure;

public interface IConfigurationDatabase
{
    string ConnectionString { get; }
}
