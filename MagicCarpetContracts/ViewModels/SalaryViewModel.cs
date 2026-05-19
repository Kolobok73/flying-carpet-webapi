using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MagicCarpetContracts.ViewModels;

public class SalaryViewModel
{
    public required string EmployeeId { get; set; }
    public required string EmployeeFIO { get; set; }
    public DateTime SalaryDate { get; set; }
    public double Salary { get; set; }
}
