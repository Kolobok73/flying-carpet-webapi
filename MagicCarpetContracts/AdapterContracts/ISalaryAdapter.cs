using MagicCarpetContracts.AdapterContracts.OperationResponses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MagicCarpetContracts.AdapterContracts;

public interface ISalaryAdapter
{
    SalaryOperationResponse GetListByPeriod(DateTime fromDate, DateTime toDate);
    SalaryOperationResponse GetListByPeriodByEmployee(DateTime fromDate, DateTime toDate, string employeeId);
    SalaryOperationResponse CalculateSalary(DateTime date);
}