using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MagicCarpetContracts.Exceptions;

public class NullListException : Exception
{
    public NullListException() : base("The returned list is null") { }
}
