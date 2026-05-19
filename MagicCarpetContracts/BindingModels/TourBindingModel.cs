using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MagicCarpetContracts.BindingModels;

public class TourBindingModel
{
    public string? Id { get; set; }
    public string? TourName { get; set; }
    public string? TourCountry { get; set; }
    public double Price { get; set; }
    public string? TourType { get; set; }
}
