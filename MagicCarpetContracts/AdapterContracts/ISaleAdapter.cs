using MagicCarpetContracts.AdapterContracts.OperationResponses;
using MagicCarpetContracts.BindingModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MagicCarpetContracts.AdapterContracts;

public interface ISaleAdapter
{
    SaleOperationResponse GetList(DateTime fromDate, DateTime toDate);

    SaleOperationResponse GetEmployeeList(string id, DateTime fromDate, DateTime toDate);

    SaleOperationResponse GetClientList(string id, DateTime fromDate, DateTime toDate);

    SaleOperationResponse GetTourList(string id, DateTime fromDate, DateTime toDate);

    SaleOperationResponse GetElement(string id);

    SaleOperationResponse MakeSale(SaleBindingModel saleModel);

    SaleOperationResponse CancelSale(string id);
}