using System;
using ShopApi.Models;
using ShopApi.Repositories;

namespace ShopApi.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public decimal CalculateBulkPrice(decimal unitPrice, int quantity)
    {
        if(unitPrice <=0 || quantity <=0)
            throw new ArgumentException("Price and quantity must be gt 0");

        decimal total = unitPrice * quantity;
        
        if(quantity >=50) return total *0.8m;
        if(quantity >=10) return total *0.9m;
       

        return total;
    }

    public async Task<Product> CreateAsync(CreateProductDto dto)
    {
        if(string.IsNullOrEmpty(dto.Name))
            throw new ArgumentException("Product name is required");
        if(dto.Price <=0)
            throw new ArgumentException("Price must be gt zero");
        if(await _repository.ExistsByNameAsync(dto.Name))
            throw new InvalidOperationException($"Product with name {dto.Name} already exist");
        
        var product = new Product
        {
            Name = dto.Name.Trim(),
            Price = dto.Price,
            Stock = dto.Stock
        };

        return await _repository.AddAsync(product);
    }

    public async Task<List<Product>> GetAllAsync(string? search = null, decimal? maxPrice = null)
    {
        var products = await _repository.GetAllAsync();

        if (!string.IsNullOrWhiteSpace(search))
        {
            products = products
                .Where(p => p.Name.Contains(search.Trim(), StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        if (maxPrice.HasValue)
        {
            products = products.Where(p => p.Price <= maxPrice.Value).ToList();
        }

        return products;
    }

    public async Task<Product?> UpdateStockAsync(int id, int quantityChange)
    {
        var product = await _repository.GetByIdAsync(id);
        if (product == null)
            return null;

        var updatedStock = (long)product.Stock + quantityChange;
        if (updatedStock < 0)
            throw new ArgumentException("Insufficient stock. Stock cannot be negative.");

        if (updatedStock > int.MaxValue)
            throw new ArgumentException("Stock quantity is too large.");

        product.Stock = (int)updatedStock;
        return product;
    }

    public Task<Product?> GetByIdAsync(int id)
    {
        return _repository.GetByIdAsync(id);
    }
}
