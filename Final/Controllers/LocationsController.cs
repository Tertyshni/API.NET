using Carentix.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Carentix.Controllers;

[ApiController]
[Route("api/locations")]
public sealed class LocationsController(ILocationService locations) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery]int page=1,[FromQuery]int pageSize=10)
        => Ok(await locations.GetAsync(page,pageSize));
}
