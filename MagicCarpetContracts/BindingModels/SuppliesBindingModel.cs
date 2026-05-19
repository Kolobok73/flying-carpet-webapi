using MagicCarpetContracts.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MagicCarpetContracts.BindingModels;

public class SuppliesBindingModel
{
    public string? Id { get; set; }
    public TourType? TourType { get; set; }
    public DateTime ProductuionDate { get; set; }
    public int Count { get; set; }
    public List<TourSuppliesBindingModel>? Tours { get; set; }
}
