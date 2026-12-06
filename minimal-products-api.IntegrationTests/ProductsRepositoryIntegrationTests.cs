using minimal_products_api.DataAccess.Repositories;
using minimal_products_api.Models;
using MongoDB.Bson;
using MongoDB.Driver;
using Shouldly;

namespace minimal_products_api.IntegrationTests;

[Collection(MongoDbCollection.Name)]
public sealed class ProductsRepositoryIntegrationTests(MongoDbFixture fixture)
{
    private ProductsRepository CreateRepository(string databaseName)
    {
        var client = new MongoClient(fixture.ConnectionString);
        return new ProductsRepository(client.GetDatabase(databaseName));
    }

    [Fact]
    public async Task SaveAsync_ShouldPersistAndRetrieveProduct_WhenNewProductIsSaved()
    {
        var repository = CreateRepository($"store_{Guid.NewGuid():N}");
        var product = Product.Create("Mechanical Keyboard", "Tactile switches", 149.99m, "Peripherals");

        await repository.SaveAsync(product);
        var loaded = await repository.GetByIdAsync(product._id!.Value);

        loaded.ShouldNotBeNull();
        loaded._id.ShouldBe(product._id);
        loaded.Name.ShouldBe("Mechanical Keyboard");
        loaded.Description.ShouldBe("Tactile switches");
        loaded.Price.ShouldBe(149.99m);
        loaded.Category.ShouldBe("Peripherals");
    }

    [Fact]
    public async Task SaveAsync_ShouldUpdateExistingProduct_WhenUpdatedAndSavedAgain()
    {
        var repository = CreateRepository($"store_{Guid.NewGuid():N}");
        var product = Product.Create("Mouse", "Wired", 39.90m, "Peripherals");
        await repository.SaveAsync(product);

        product.UpdateDetails("Mouse Pro", "Wireless", 79.90m, "Gaming");
        await repository.SaveAsync(product);

        var loaded = await repository.GetByIdAsync(product._id!.Value);
        loaded.ShouldNotBeNull();
        loaded.Name.ShouldBe("Mouse Pro");
        loaded.Description.ShouldBe("Wireless");
        loaded.Price.ShouldBe(79.90m);
        loaded.Category.ShouldBe("Gaming");
    }

    [Fact]
    public async Task GetTopAsync_ShouldRespectLimitAndClamp_WhenMultipleProductsExist()
    {
        var repository = CreateRepository($"store_{Guid.NewGuid():N}");
        for (var i = 1; i <= 5; i++)
        {
            await repository.SaveAsync(Product.Create($"Item {i}", null, i * 10m, "Catalog"));
        }

        var topThree = await repository.GetTopAsync(3);
        var clampedMin = await repository.GetTopAsync(0);

        topThree.Count.ShouldBe(3);
        clampedMin.Count.ShouldBe(1);
    }

    [Fact]
    public async Task DeleteAsync_ShouldRemoveProduct_WhenProductExists()
    {
        var repository = CreateRepository($"store_{Guid.NewGuid():N}");
        var product = Product.Create("Monitor", "27 inch", 299.00m, "Displays");
        await repository.SaveAsync(product);

        var firstDelete = await repository.DeleteAsync(product._id!.Value);
        var secondDelete = await repository.DeleteAsync(product._id!.Value);
        var afterDelete = await repository.GetByIdAsync(product._id!.Value);

        firstDelete.ShouldBeTrue();
        secondDelete.ShouldBeFalse();
        afterDelete.ShouldBeNull();
        (await repository.DeleteAsync(ObjectId.GenerateNewId())).ShouldBeFalse();
    }
}
