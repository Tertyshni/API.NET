using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using ShopApi.Models;

namespace ShopApi.IntegrationTests;

public class ProductEndpointsTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ProductEndpointsTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetAll_ReturnsOkAndInitialProducts()
    {
        var response = await _client.GetAsync("/api/products");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var products = await response.Content.ReadFromJsonAsync<List<Product>>();
        Assert.NotNull(products);
        Assert.True(products.Count >= 2);
    }

    [Fact]
    public async Task GetAll_FiltersProductsBySearchAndMaxPrice()
    {
        var response = await _client.GetAsync("/api/products?search=Product&maxPrice=2000");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var products = await response.Content.ReadFromJsonAsync<List<Product>>();

        Assert.NotNull(products);
        var product = Assert.Single(products);
        Assert.Equal("Product2", product.Name);
        Assert.True(product.Price <= 2000m);
    }

    [Fact]
    public async Task GetAll_ReturnsEmptyList_WhenNoProductsMatch()
    {
        var response = await _client.GetAsync("/api/products?search=NoSuchProduct");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var products = await response.Content.ReadFromJsonAsync<List<Product>>();

        Assert.NotNull(products);
        Assert.Empty(products);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenProductDoesNotExist()
    {
        var response = await _client.GetAsync("/api/products/9999");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Create_CreatesProduct_AndReturnsCreatedWithLocation()
    {
        var newProduct = new CreateProductDto
        {
            Name = $"Xiaomi 17 Pro Max {Guid.NewGuid()}",
            Price = 2400m,
            Stock = 7
        };

        var response = await _client.PostAsJsonAsync("/api/products", newProduct);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);

        var created = await response.Content.ReadFromJsonAsync<Product>();
        Assert.NotNull(created);
        Assert.Equal(newProduct.Name.Trim(), created.Name);

        var getResponse = await _client.GetAsync($"/api/products/{created.Id}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
    }

    [Fact]
    public async Task UpdateStock_ReturnsOk_WhenStockIsIncreased()
    {
        var response = await _client.PatchAsJsonAsync(
            "/api/products/1/stock",
            new UpdateStockDto { QuantityChange = 5 });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var updated = await response.Content.ReadFromJsonAsync<Product>();

        Assert.NotNull(updated);
        Assert.Equal(15, updated.Stock);
    }

    [Fact]
    public async Task UpdateStock_ReturnsBadRequest_WhenDecreasingMoreThanAvailable()
    {
        var response = await _client.PatchAsJsonAsync(
            "/api/products/1/stock",
            new UpdateStockDto { QuantityChange = -11 });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UpdateStock_ReturnsNotFound_WhenProductDoesNotExist()
    {
        var response = await _client.PatchAsJsonAsync(
            "/api/products/9999/stock",
            new UpdateStockDto { QuantityChange = 5 });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
