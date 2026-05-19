using MagicCarpetContracts.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MagicCarpetContracts.ViewModels;

public class SuppliesViewModel
{
    public required string Id { get; set; }
    public required TourType TourType { get; set; }
    public DateTime ProductuionDate { get; set; }
    public int Count { get; set; }
    public required List<TourSuppliesViewModel> Tours { get; set; }
}
