using AutoMapper;
using MagicCarpetContracts.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MagicCarpetDatabase.Models;

[AutoMap(typeof(TourAgencyDataModel), ReverseMap = true)]
public class TourAgency
{
    public required string AgencyId { get; set; }
    public required string TourId { get; set; }
    public int Count { get; set; }
    public Agency? Agencies { get; set; }
    public Tour? Tours { get; set; }
}
