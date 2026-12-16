using Moq;
using ShopApi.Models;
using ShopApi.Repositories;
using ShopApi.Services;

namespace ShopApi.UnitTests;

public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _repoMock;
    private readonly ProductService _service;

    public ProductServiceTests()
    {
        _repoMock = new Mock<IProductRepository>();
        _service = new ProductService(_repoMock.Object);
    }

    [Theory]
    [InlineData(100, 5, 500)]
    [InlineData(100, 9, 900)]
    [InlineData(100, 10, 900)]
    [InlineData(100, 49, 4410)]
    [InlineData(100, 50, 4000)]
    public void CalculateBulkPrice_AppliesCorrectDiscount_BasedOnQuantity(
        decimal price, int quantity, decimal expectedTotal)
    {
        var result = _service.CalculateBulkPrice(price, quantity);

        Assert.Equal(expectedTotal, result);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CreateAsync_ThrowsArgumentException_WhenNameIsEmptyOrWhitespace(string name)
    {
        var dto = new CreateProductDto { Name = name, Price = 100m, Stock = 5 };

        await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateAsync(dto));

        _repoMock.Verify(r => r.ExistsByNameAsync(It.IsAny<string>()), Times.Never);
        _repoMock.Verify(r => r.AddAsync(It.IsAny<Product>()), Times.Never);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100.50)]
    public async Task CreateAsync_ThrowsArgumentException_WhenPriceIsNotPositive(decimal price)
    {
        var dto = new CreateProductDto { Name = "Laptop", Price = price, Stock = 5 };

        await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateAsync(dto));

        _repoMock.Verify(r => r.ExistsByNameAsync(It.IsAny<string>()), Times.Never);
        _repoMock.Verify(r => r.AddAsync(It.IsAny<Product>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_ThrowsArgumentException_WhenStockIsNegative()
    {
        var dto = new CreateProductDto { Name = "Laptop", Price = 100m, Stock = -1 };

        await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateAsync(dto));

        _repoMock.Verify(r => r.ExistsByNameAsync(It.IsAny<string>()), Times.Never);
        _repoMock.Verify(r => r.AddAsync(It.IsAny<Product>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_CreatesAndReturnsProduct_WhenDataIsValid()
    {
        var dto = new CreateProductDto { Name = " Laptop 14\" ", Price = 1200m, Stock = 4 };

        _repoMock.Setup(r => r.ExistsByNameAsync(dto.Name)).ReturnsAsync(false);
        _repoMock.Setup(r => r.AddAsync(It.IsAny<Product>()))
            .ReturnsAsync((Product p) => { p.Id = 99; return p; });

        var result = await _service.CreateAsync(dto);

        Assert.Equal(99, result.Id);
        Assert.Equal("Laptop 14\"", result.Name);
        _repoMock.Verify(r => r.AddAsync(It.IsAny<Product>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_ThrowsInvalidOperationException_WhenProductNameExists()
    {
        var dto = new CreateProductDto { Name = " Laptop 14\" ", Price = 1200m, Stock = 4 };
        _repoMock.Setup(r => r.ExistsByNameAsync(dto.Name)).ReturnsAsync(true);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _service.CreateAsync(dto));

        _repoMock.Verify(r => r.AddAsync(It.IsAny<Product>()), Times.Never);
    }

    [Fact]
    public async Task PurchaseAsync_CalculatesTotal_DecreasesStock_AndUpdatesProductOnce()
    {
        var product = new Product { Id = 1, Name = "Laptop", Price = 100m, Stock = 20 };
        _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(product);

        var total = await _service.PurchaseAsync(productId: 1, quantity: 10);

        Assert.Equal(900m, total);
        Assert.Equal(10, product.Stock);
        _repoMock.Verify(r => r.UpdateAsync(It.Is<Product>(p => p.Id == 1 && p.Stock == 10)), Times.Once);
    }
}
