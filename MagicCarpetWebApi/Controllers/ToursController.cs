using MagicCarpetContracts.AdapterContracts;
using MagicCarpetContracts.BindingModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MagicCarpetWebApi.Controllers;

[Authorize]
[Route("api/[controller]/[action]")]
[ApiController]
[Produces("application/json")]
public class ToursController(ITourAdapter adapter) : ControllerBase
{
    private readonly ITourAdapter _adapter = adapter;

    [HttpGet]
    public IActionResult GetRecords(bool includeDeleted)
    {
        return _adapter.GetList(includeDeleted).GetResponse(Request, Response);
    }

    [HttpGet]
    public IActionResult GetHistory(string id)
    {
        return _adapter.GetHistory(id).GetResponse(Request, Response);
    }

    [HttpGet("{data}")]
    public IActionResult GetRecord(string data)
    {
        return _adapter.GetElement(data).GetResponse(Request, Response);
    }

    [HttpPost]
    public IActionResult Register([FromBody] TourBindingModel model)
    {
        return _adapter.RegisterTour(model).GetResponse(Request, Response);
    }

    [HttpPut]
    public IActionResult ChangeInfo([FromBody] TourBindingModel model)
    {
        return _adapter.ChangeTourInfo(model).GetResponse(Request, Response);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(string id)
    {
        return _adapter.RemoveTour(id).GetResponse(Request, Response);
    }
}
