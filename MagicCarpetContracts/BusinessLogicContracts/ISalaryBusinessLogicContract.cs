using MagicCarpetContracts.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MagicCarpetContracts.BuisnessLogicContracts;

public interface ISalaryBusinessLogicContract
{
    List<SalaryDataModel> GetAllSalariesByPeriod(DateTime fromDate, DateTime toDate);

    List<SalaryDataModel> GetAllSalariesByPeriodByEmployee(DateTime fromDate, DateTime toDate, string employeeId);

    void CalculateSalaryByMounth(DateTime date);
}
