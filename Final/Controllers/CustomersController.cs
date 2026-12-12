using Carentix.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Carentix.Controllers;

[ApiController]
[Authorize(Roles="Admin")]
[Route("api/customers")]
public sealed class CustomersController(IUserService users) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery]int page=1,[FromQuery]int pageSize=10)
    {
        var result = await users.GetAsync(page,pageSize);
        var safeItems = result.Items.Select(x => new { x.Id, x.FullName, x.Email, Role = x.Role.ToString(), x.EmailConfirmed, x.CreatedAt });
        return Ok(new { Items = safeItems, result.Page, result.PageSize, result.TotalCount });
    }
}
