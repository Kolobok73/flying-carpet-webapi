using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MagicCarpetContracts.BindingModels;

public class TourAgencyBindingModel
{
    public string? AgencyId { get; set; }
    public string? TourId { get; set; }
    public int Count { get; set; }
}
