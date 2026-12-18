using Microsoft.AspNetCore.Mvc;
using ShopApi.Models;
using ShopApi.Services;

namespace ShopApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<ActionResult<List<Product>>> GetAll(
            [FromQuery] string? search,
            [FromQuery] decimal? maxPrice)
        {
            var products = await _productService.GetAllAsync(search, maxPrice);
            return Ok(products);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Product>> GetById(int id)
        {
            var product = await _productService.GetByIdAsync(id);
            if (product == null)
                return NotFound(new { Message = $"Product with id:{id} not found" });

            return Ok(product);
        }

        [HttpPost]
        public async Task<ActionResult<Product>> Create([FromBody] CreateProductDto request)
        {
            try
            {
                var created = await _productService.CreateAsync(request);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { Error = ex.Message });
            }
        }

        [HttpPatch("{id:int}/stock")]
        public async Task<ActionResult<Product>> UpdateStock(
            int id,
            [FromBody] UpdateStockDto request)
        {
            try
            {
                var updated = await _productService.UpdateStockAsync(id, request.QuantityChange);
                if (updated == null)
                    return NotFound(new { Message = $"Product with id:{id} not found" });

                return Ok(updated);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }
    }
}
