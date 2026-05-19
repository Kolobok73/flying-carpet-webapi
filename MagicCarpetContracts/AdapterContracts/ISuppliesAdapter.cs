using MagicCarpetContracts.AdapterContracts.OperationResponses;
using MagicCarpetContracts.BindingModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MagicCarpetContracts.AdapterContracts;

public interface ISuppliesAdapter
{
    SuppliesOperationResponse GetAllComponents();
    SuppliesOperationResponse GetComponentByData(string data);
    SuppliesOperationResponse InsertComponent(SuppliesBindingModel componentDataModel);
    SuppliesOperationResponse UpdateComponent(SuppliesBindingModel componentDataModel);
}
