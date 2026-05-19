using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MagicCarpetContracts.ViewModels;

public class ClientViewModel
{
    public required string Id { get; set; }

    public required string FIO { get; set; }

    public required string PhoneNumber { get; set; }

    public double DiscountSize { get; set; }
}
