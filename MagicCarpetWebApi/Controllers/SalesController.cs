using MagicCarpetContracts.AdapterContracts;
using MagicCarpetContracts.BindingModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MagicCarpetWebApi.Controllers;

[Authorize]
[Route("api/[controller]/[action]")]
[ApiController]
[Produces("application/json")]
public class SalesController(ISaleAdapter adapter) : ControllerBase
{
    private readonly ISaleAdapter _adapter = adapter;

    [HttpGet]
    public IActionResult GetRecords(DateTime fromDate, DateTime toDate)
    {
        return _adapter.GetList(fromDate, toDate).GetResponse(Request, Response);
    }

    [HttpGet]
    public IActionResult GetEmployeeRecords(string id, DateTime fromDate, DateTime toDate)
    {
        return _adapter.GetEmployeeList(id, fromDate, toDate).GetResponse(Request, Response);
    }

    [HttpGet]
    public IActionResult GetClientRecords(string id, DateTime fromDate, DateTime toDate)
    {
        return _adapter.GetClientList(id, fromDate, toDate).GetResponse(Request, Response);
    }

    [HttpGet]
    public IActionResult GetTourRecords(string id, DateTime fromDate, DateTime toDate)
    {
        return _adapter.GetTourList(id, fromDate, toDate).GetResponse(Request, Response);
    }

    [HttpGet("{data}")]
    public IActionResult GetRecord(string data)
    {
        return _adapter.GetElement(data).GetResponse(Request, Response);
    }

    [HttpPost]
    public IActionResult Sale([FromBody] SaleBindingModel model)
    {
        return _adapter.MakeSale(model).GetResponse(Request, Response);
    }

    [HttpDelete("{id}")]
    public IActionResult Cancel(string id)
    {
        return _adapter.CancelSale(id).GetResponse(Request, Response);
    }
}
