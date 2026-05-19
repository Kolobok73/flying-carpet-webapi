using MagicCarpetContracts.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MagicCarpetContracts.BuisnessLogicContracts;

public interface ISaleBusinessLogicContract
{
    List<SaleDataModel> GetAllSalesByPeriod(DateTime fromDate, DateTime toDate);

    List<SaleDataModel> GetAllSalesByEmployeeByPeriod(string employeeId, DateTime fromDate, DateTime toDate);

    List<SaleDataModel> GetAllSalesByClientByPeriod(string clientId, DateTime fromDate, DateTime toDate);

    List<SaleDataModel> GetAllSalesByTourByPeriod(string tourId, DateTime fromDate, DateTime toDate);

    SaleDataModel GetSaleByData(string data);

    void InsertSale(SaleDataModel saleDataModel);

    void CancelSale(string id);
}
