using MagicCarpetContracts.DataModels;
using MagicCarpetContracts.Infrastructure;
using MagicCarpetContracts.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MagicCarpetContracts.AdapterContracts.OperationResponses;

public class AgencyOperationResponse : OperationResponse
{
    public static AgencyOperationResponse OK(List<AgencyViewModel> data) => OK<AgencyOperationResponse, List<AgencyViewModel>>(data);

    public static AgencyOperationResponse OK(AgencyViewModel data) => OK<AgencyOperationResponse, AgencyViewModel>(data);

    public static AgencyOperationResponse NoContent() => NoContent<AgencyOperationResponse>();

    public static AgencyOperationResponse NotFound(string message) => NotFound<AgencyOperationResponse>(message);

    public static AgencyOperationResponse BadRequest(string message) => BadRequest<AgencyOperationResponse>(message);

    public static AgencyOperationResponse InternalServerError(string message) => InternalServerError<AgencyOperationResponse>(message);
}

