using ShopApi.Models;

namespace ShopApi.Repositories;

public class MemoryProductRepository : IProductRepository
{
    private readonly List<Product> _products = new()
    {
        new Product { Id = 1, Name = "Product1", Price = 3500m, Stock = 10 },
        new Product { Id = 2, Name = "Product2", Price = 1800m, Stock = 5 }
    };

    public Task<Product> AddAsync(Product product)
    {
        product.Id = _products.Count > 0 ? _products.Max(p => p.Id) + 1 : 1;
        _products.Add(product);
        return Task.FromResult(product);
    }

    public Task UpdateAsync(Product product)
    {
        var index = _products.FindIndex(p => p.Id == product.Id);
        if (index < 0)
            throw new InvalidOperationException($"Product with id {product.Id} was not found");

        _products[index] = product;
        return Task.CompletedTask;
    }

    public Task<bool> ExistsByNameAsync(string name)
    {
        return Task.FromResult(
            _products.Any(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
        );
    }

    public Task<List<Product>> GetAllAsync()
    {
        return Task.FromResult(_products.ToList());
    }

    public Task<Product?> GetByIdAsync(int id)
    {
        return Task.FromResult(_products.FirstOrDefault(p => p.Id == id));
    }
}
