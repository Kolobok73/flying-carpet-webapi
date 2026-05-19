using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MagicCarpetContracts.BindingModels;

public class EmployeeBindingModel
{
    public string? Id { get; set; }

    public string? FIO { get; set; }

    public string? Email { get; set; }

    public string? PostId { get; set; }

    public DateTime BirthDate { get; set; }

    public DateTime EmploymentDate { get; set; }
}
