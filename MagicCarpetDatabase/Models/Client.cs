using AutoMapper;
using MagicCarpetContracts.DataModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MagicCarpetDatabase.Models;

[AutoMap(typeof(ClientDataModel), ReverseMap = true)]
public class Client
{
    public required string Id { get; set; }

    public required string FIO { get; set; } 

    public required string PhoneNumber { get;  set; } 

    public double DiscountSize { get;  set; }
    [ForeignKey("ClientId")]
    public List<Sale>? Sales { get; set; }
}
