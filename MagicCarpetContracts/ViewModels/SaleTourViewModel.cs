using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MagicCarpetContracts.ViewModels;

public class SaleTourViewModel
{
    public required string TourId { get; set; }

    public required string TourName { get; set; }

    public int Count { get; set; }

    public double Price { get; set; }
}
