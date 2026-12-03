
using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProductCatalog.Api.Data;
using ProductCatalog.Api.Models;
using ProductCatalog.Tests.Infrastructure;
using Xunit;

namespace ProductCatalog.Tests;

public class ProductIntegrationTests
    : IClassFixture<SqlServerWebApplicationFactory>
{
    private readonly HttpClient _client;
private readonly SqlServerWebApplicationFactory _factory;

public ProductIntegrationTests(SqlServerWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task AddProduct_ShouldPersistProductInDatabase()
    {
        // Arrange
        var uniqueName = "Integration-" + Guid.NewGuid().ToString("N")[..8];

        var product = new Product
        {
            Name = uniqueName,
            Price = 149.99m
        };

        // Act : envoyer le produit à l'API
        var response = await _client.PostAsJsonAsync(
            "/api/create-product", product);

        // Assert : vérifier la réponse HTTP
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        // Assert : vérifier directement dans SQL Server
        using var scope = _factory.Services.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        var savedProduct = await db.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Name == uniqueName);

        Assert.NotNull(savedProduct);
        Assert.Equal(149.99m, savedProduct.Price);
    }
}
