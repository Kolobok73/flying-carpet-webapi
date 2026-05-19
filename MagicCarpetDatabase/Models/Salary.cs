using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MagicCarpetDatabase.Models;

public class Salary
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public required string EmployeeId { get; set; }
    public DateTime SalaryDate { get; set; } 
    public double EmployeeSalary { get; set; }
    public Employee? Employee { get; set; }
}
