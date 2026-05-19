using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MagicCarpetContracts.ViewModels;

public class TourAgencyViewModel
{
    public required string AgencyId { get; set; }
    public required string TourId { get; set; }
    public int Count { get; set; }
}
