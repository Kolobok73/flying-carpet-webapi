using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MagicCarpetContracts.ViewModels;

public class SaleViewModel
{
    public required string Id { get; set; }

    public required string EmployeeId { get; set; }

    public required string EmployeeFIO { get; set; }

    public string? ClientId { get; set; }

    public string? ClientFIO { get; set; }

    public DateTime SaleDate { get; set; }

    public double Sum { get; set; }

    public required string DiscountType { get; set; }

    public double Discount { get; set; }

    public bool IsCancel { get; set; }

    public required List<SaleTourViewModel> Tours { get; set; }
}
