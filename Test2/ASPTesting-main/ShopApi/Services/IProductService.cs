using ShopApi.Models;

namespace ShopApi.Services;

public interface IProductService
{
    Task<List<Product>> GetAllAsync(string? search = null, decimal? maxPrice = null);
    Task<Product?> GetByIdAsync(int id);
    Task<Product> CreateAsync(CreateProductDto dto);
    Task<Product?> UpdateStockAsync(int id, int quantityChange);
    decimal CalculateBulkPrice(decimal unitPrice, int quantity);
}
