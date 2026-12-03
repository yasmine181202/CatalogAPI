
using System.Net;
using System.Net.Http.Json;
using ProductCatalog.Api.Models;
using ProductCatalog.Tests.Infrastructure;

namespace ProductCatalog.Tests;

public class ProductUnitTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public ProductUnitTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    // Test 1 : création d'un produit
    [Fact]
    public async Task AddProduct_ReturnsCreated_WhenProductIsValid()
    {
        var newProduct = new Product
        {
            Name = "Clavier Mecanique",
            Price = 89.50m
        };

        var response = await _client.PostAsJsonAsync(
            "/api/create-product", newProduct);

        
       Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var createdProduct =
            await response.Content.ReadFromJsonAsync<Product>();

        Assert.NotNull(createdProduct);
        Assert.Equal("Clavier Mecanique", createdProduct.Name);
        Assert.Equal(89.50m, createdProduct.Price);
    }

    // Test 2 : listing des produits
    [Fact]
    public async Task GetAllProducts_ReturnsOkAndProductList()
    {
        await _client.PostAsJsonAsync(
            "/api/create-product",
            new Product
            {
                Name = "Ecran 27 pouces",
                Price = 250.00m
            });

        var response = await _client.GetAsync(
            "/api/get-all-products");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var products =
            await response.Content.ReadFromJsonAsync<List<Product>>();

        Assert.NotNull(products);
        Assert.NotEmpty(products);
        Assert.Contains(products,
            p => p.Name == "Ecran 27 pouces");
    }
}
