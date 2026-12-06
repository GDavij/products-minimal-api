using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using minimal_products_api.App.Products;
using MongoDB.Bson;
using Shouldly;

namespace minimal_products_api.IntegrationTests;

[Collection(MongoDbCollection.Name)]
public sealed class ProductsEndpointsIntegrationTests(MongoDbFixture fixture)
{
    private WebApplicationFactory<Program> CreateFactory() =>
        new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Testing");
                builder.ConfigureAppConfiguration((_, config) =>
                {
                    config.AddInMemoryCollection(new Dictionary<string, string?>
                    {
                        ["ConnectionStrings:MongoDb"] = fixture.ConnectionString
                    });
                });
            });

    [Fact]
    public async Task ProductEndpoints_ShouldCreateGetListAndDelete_WhenBackedByRealMongoDb()
    {
        await using var factory = CreateFactory();
        using var client = factory.CreateClient();

        var uniqueName = $"Webcam-{Guid.NewGuid():N}";
        var createRequest = new CreateProductRequest(uniqueName, "4K USB-C", 129.50m, "Video");

        // Create
        var createResponse = await client.PostAsJsonAsync("/products", createRequest);
        createResponse.StatusCode.ShouldBe(HttpStatusCode.Created);
        var created = await createResponse.Content.ReadFromJsonAsync<ProductResponse>();
        created.ShouldNotBeNull();
        created.Name.ShouldBe(uniqueName);

        // Get by id
        var getResponse = await client.GetAsync($"/products/{created.Id}");
        getResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        var fetched = await getResponse.Content.ReadFromJsonAsync<ProductResponse>();
        fetched.ShouldNotBeNull();
        fetched.Id.ShouldBe(created.Id);

        // List
        var listResponse = await client.GetAsync("/products?limit=100");
        listResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        var listed = await listResponse.Content.ReadFromJsonAsync<List<ProductResponse>>();
        listed.ShouldNotBeNull();
        listed.ShouldContain(p => p.Id == created.Id);

        // Delete
        var deleteResponse = await client.DeleteAsync($"/products/{created.Id}");
        deleteResponse.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        // Confirm deleted
        var afterDeleteResponse = await client.GetAsync($"/products/{created.Id}");
        afterDeleteResponse.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetProductById_ShouldReturnNotFound_WhenIdDoesNotExistInMongoDb()
    {
        await using var factory = CreateFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync($"/products/{ObjectId.GenerateNewId()}");

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }
}
