using MagicCarpetContracts.AdapterContracts.OperationResponses;
using MagicCarpetContracts.BindingModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MagicCarpetContracts.AdapterContracts;

public interface IClientAdapter
{
    ClientOperationResponse GetList();

    ClientOperationResponse GetElement(string data);

    ClientOperationResponse RegisterClient(ClientBindingModel clientModel);

    ClientOperationResponse ChangeClientInfo(ClientBindingModel clientModel);

    ClientOperationResponse RemoveClient(string id);
}
