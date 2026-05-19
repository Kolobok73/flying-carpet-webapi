using AutoMapper;
using MagicCarpetContracts.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MagicCarpetDatabase.Models;

[AutoMap(typeof(TourSuppliesDataModel), ReverseMap = true)]
public class TourSupplies
{
    public required string SuppliesId { get; set; }
    public required string TourId { get; set; }
    public int Count { get; set; }
    public Supplies? Supplies { get; set; }
    public Tour? Tours { get; set; }
}
