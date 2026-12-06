using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using minimal_products_api.App.Products;
using minimal_products_api.DataAccess.Repositories;
using minimal_products_api.Models;
using MongoDB.Bson;
using NSubstitute;
using Shouldly;

namespace minimal_products_api.Tests;

public sealed class ProductsEndpointsTests
{
    private static WebApplicationFactory<Program> CreateFactory(IProductsRepository repository) =>
        new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Testing");
                builder.ConfigureServices(services =>
                {
                    services.RemoveAll<IProductsRepository>();
                    services.AddScoped(_ => repository);
                });
            });

    [Fact]
    public async Task ListProducts_ShouldReturnOkWithProducts_WhenProductsExist()
    {
        // Arrange
        var repository = Substitute.For<IProductsRepository>();
        var products = new List<Product>
        {
            Product.Create("Keyboard", "Mechanical", 120m, "Peripherals"),
            Product.Create("Mouse", "Wireless", 60m, "Peripherals")
        };
        repository.GetTopAsync(20, Arg.Any<CancellationToken>()).Returns(products);

        await using var factory = CreateFactory(repository);
        using var client = factory.CreateClient();

        // Act
        var response = await client.GetAsync("/products");
        var body = await response.Content.ReadFromJsonAsync<List<ProductResponse>>();

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        body.ShouldNotBeNull();
        body.Count.ShouldBe(2);
        body[0].Name.ShouldBe("Keyboard");
    }

    [Fact]
    public async Task GetProductById_ShouldReturnBadRequest_WhenIdIsNotValidObjectId()
    {
        // Arrange
        var repository = Substitute.For<IProductsRepository>();
        await using var factory = CreateFactory(repository);
        using var client = factory.CreateClient();

        // Act
        var response = await client.GetAsync("/products/not-an-object-id");

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetProductById_ShouldReturnNotFound_WhenProductDoesNotExist()
    {
        // Arrange
        var repository = Substitute.For<IProductsRepository>();
        var id = ObjectId.GenerateNewId();
        repository.GetByIdAsync(id, Arg.Any<CancellationToken>()).Returns((Product?)null);

        await using var factory = CreateFactory(repository);
        using var client = factory.CreateClient();

        // Act
        var response = await client.GetAsync($"/products/{id}");

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CreateProduct_ShouldReturnCreatedAndSaveEntity_WhenRequestIsValid()
    {
        // Arrange
        var repository = Substitute.For<IProductsRepository>();
        await using var factory = CreateFactory(repository);
        using var client = factory.CreateClient();
        var request = new CreateProductRequest("Webcam", "1080p USB-C", 89.90m, "Video");

        // Act
        var response = await client.PostAsJsonAsync("/products", request);
        var created = await response.Content.ReadFromJsonAsync<ProductResponse>();

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        created.ShouldNotBeNull();
        created.Name.ShouldBe("Webcam");
        created.Price.ShouldBe(89.90m);
        await repository.Received(1).SaveAsync(
            Arg.Is<Product>(p => p.Name == "Webcam" && p.Category == "Video"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateProduct_ShouldReturnBadRequest_WhenPayloadIsInvalid()
    {
        // Arrange
        var repository = Substitute.For<IProductsRepository>();
        await using var factory = CreateFactory(repository);
        using var client = factory.CreateClient();
        var invalidRequest = new CreateProductRequest("", null, 0m, "");

        // Act
        var response = await client.PostAsJsonAsync("/products", invalidRequest);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        await repository.DidNotReceive().SaveAsync(Arg.Any<Product>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeleteProduct_ShouldReturnNoContent_WhenProductExists()
    {
        // Arrange
        var repository = Substitute.For<IProductsRepository>();
        var id = ObjectId.GenerateNewId();
        repository.DeleteAsync(id, Arg.Any<CancellationToken>()).Returns(true);

        await using var factory = CreateFactory(repository);
        using var client = factory.CreateClient();

        // Act
        var response = await client.DeleteAsync($"/products/{id}");

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);
    }
}
