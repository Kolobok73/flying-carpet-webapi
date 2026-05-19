using MagicCarpetContracts.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MagicCarpetContracts.BindingModels;

public class AgencyBindingModel
{
    public string? Id { get; set; }
    public TourType? TourType { get; set; }
    public int Count { get; set; }
    public List<TourAgencyBindingModel>? Tours { get; set; }
}
