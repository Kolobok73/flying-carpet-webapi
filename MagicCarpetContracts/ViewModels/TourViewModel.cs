using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MagicCarpetContracts.ViewModels;

public class TourViewModel
{
    public required string Id { get; set; }

    public required string TourName { get; set; }

    public required string TourType { get; set; }

    public string? TourCountry { get; set; }

    public double Price { get; set; }
}
