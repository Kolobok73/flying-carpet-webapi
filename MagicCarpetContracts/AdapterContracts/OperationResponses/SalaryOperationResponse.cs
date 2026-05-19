using MagicCarpetContracts.Infrastructure;
using MagicCarpetContracts.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MagicCarpetContracts.AdapterContracts.OperationResponses;

public class SalaryOperationResponse : OperationResponse
{
    public static SalaryOperationResponse OK(List<SalaryViewModel> data) => OK<SalaryOperationResponse, List<SalaryViewModel>>(data);
    public static SalaryOperationResponse NoContent() => NoContent<SalaryOperationResponse>();
    public static SalaryOperationResponse NotFound(string message) => NotFound<SalaryOperationResponse>(message);
    public static SalaryOperationResponse BadRequest(string message) => BadRequest<SalaryOperationResponse>(message);
    public static SalaryOperationResponse InternalServerError(string message) => InternalServerError<SalaryOperationResponse>(message);
}
