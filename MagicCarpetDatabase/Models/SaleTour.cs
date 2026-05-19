using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MagicCarpetDatabase.Models;

public class SaleTour
{
    public required string SaleId { get; set; } 

    public required string TourId { get; set; } 

    public int Count { get; set; }

    public double Price { get; set; }

    public Sale? Sale { get; set; }

    public Tour? Tour { get; set; }
}
