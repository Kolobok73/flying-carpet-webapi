using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MagicCarpetContracts.Enums;
[Flags]
public enum DiscountType
{
    None = 0,
    OnSale = 1,
    RegularCustomer = 2,
    Certificate = 4
}
