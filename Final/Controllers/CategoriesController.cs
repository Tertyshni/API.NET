using Carentix.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Carentix.Controllers;

[ApiController]
[Route("api/categories")]
public sealed class CategoriesController(ICategoryService categories) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get() => Ok(await categories.GetAllAsync());
}
