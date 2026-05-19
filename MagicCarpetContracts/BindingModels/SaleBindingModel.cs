using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MagicCarpetContracts.BindingModels;

public class SaleBindingModel
{
    public string? Id { get; set; }

    public string? EmployeeId { get; set; }

    public string? ClientId { get; set; }

    public int DiscountType { get; set; }

    public List<SaleTourBindingModel>? Tours { get; set; }
}
