using AutoMapper;
using MagicCarpetContracts.DataModels;
using MagicCarpetContracts.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MagicCarpetDatabase.Models;

[AutoMap(typeof(TourDataModel), ReverseMap = true)]
public class Tour
{
    public required string Id { get; set; } 
    public required string TourName { get; set; } 
    public string? TourCountry { get; set; } 
    public double Price { get; set; } 
    public required TourType TourType { get; set; }
    [ForeignKey("TourId")]
    public List<SaleTour>? SaleTours { get; set; }
    [ForeignKey("TourId")]
    public List<TourHistory>? TourHistories { get; set; }
    [ForeignKey("SuppliesesId")]
    public List<TourSupplies>? TourSupplies { get; set; }
    [ForeignKey("AgenciesId")]
    public List<TourAgency>? TourAgency { get; set; }
}
