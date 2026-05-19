using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MagicCarpetContracts.BindingModels;

public class ClientBindingModel
{
    public string? Id { get; set; }

    public string? FIO { get; set; }

    public string? PhoneNumber { get; set; }

    public double DiscountSize { get; set; }
}