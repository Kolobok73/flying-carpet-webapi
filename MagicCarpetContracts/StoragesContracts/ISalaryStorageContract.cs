using MagicCarpetContracts.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MagicCarpetContracts.StoragesContracts;

public interface ISalaryStorageContract
{
    List<SalaryDataModel> GetList(DateTime? startDate, DateTime? endDate, string? employeeId = null);

    void AddElement(SalaryDataModel salaryDataModel);
}
