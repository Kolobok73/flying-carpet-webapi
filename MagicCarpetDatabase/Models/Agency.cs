using AutoMapper;
using MagicCarpetContracts.DataModels;
using MagicCarpetContracts.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MagicCarpetDatabase.Models;

[AutoMap(typeof(AgencyDataModel), ReverseMap = true)] 
public class Agency
{
    public required string Id { get; set; }
    public required TourType TourType { get; set; }
    public required int Count { get; set; }

    [ForeignKey("AgencyId")]
    public List<TourAgency>? Tours { get; set; }
}
