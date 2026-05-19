using MagicCarpetContracts.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MagicCarpetContracts.ViewModels;

public class AgencyViewModel
{
    public required string Id { get; set; }
    public required TourType TourType { get; set; }
    public required int Count { get; set; }
    public required List<TourAgencyViewModel> Tours { get; set; }
}
