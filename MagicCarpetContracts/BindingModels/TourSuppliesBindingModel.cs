using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MagicCarpetContracts.BindingModels;

public class TourSuppliesBindingModel
{
    public string? SuppliesId { get; set; }
    public string? TourId { get; set; }
    public int Count { get; set; }
}
