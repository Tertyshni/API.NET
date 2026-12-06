using MediatR;
using Microsoft.AspNetCore.Mvc;
using p48_lessons_asp.Features.Products.Commands.CreateProduct;
using p48_lessons_asp.Features.Products.Commands.CreateProductImage;
using p48_lessons_asp.Features.Products.Queries.GetProducts;
using p48_lessons_asp.Models.ProductRequestModels;

namespace p48_lessons_asp.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetProducts(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetProductsQuery(), cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateProduct(
        [FromBody] CreateProductModel model,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new CreateProductCommand(model), cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost("product-image")]
    public async Task<IActionResult> CreateProductImage(
        [FromForm] CreateProductImageRequest model,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new CreateProductImageCommand(model), cancellationToken);
        return StatusCode(result.StatusCode, result);
    }
}
