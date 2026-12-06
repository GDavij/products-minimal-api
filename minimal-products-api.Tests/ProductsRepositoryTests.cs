using minimal_products_api.DataAccess.Repositories;
using minimal_products_api.Models;
using MongoDB.Bson;
using MongoDB.Driver;
using NSubstitute;
using Shouldly;

namespace minimal_products_api.Tests;

public sealed class ProductsRepositoryTests
{
    [Fact]
    public void ProductsRepository_ShouldResolveProductsCollection_WhenConstructed()
    {
        // Arrange
        var database = Substitute.For<IMongoDatabase>();
        var collection = Substitute.For<IMongoCollection<Product>>();
        database.GetCollection<Product>("Products").Returns(collection);

        // Act
        var repository = new ProductsRepository(database);

        // Assert
        repository.ShouldNotBeNull();
        database.Received(1).GetCollection<Product>("Products");
    }

    [Fact]
    public async Task SaveAsync_ShouldCallReplaceOneWithUpsert_WhenProductHasId()
    {
        // Arrange
        var database = Substitute.For<IMongoDatabase>();
        var collection = Substitute.For<IMongoCollection<Product>>();
        database.GetCollection<Product>("Products").Returns(collection);
        var repository = new ProductsRepository(database);
        var product = Product.Create("Monitor", "27 inch 4K", 399.99m, "Displays");

        // Act
        await repository.SaveAsync(product, CancellationToken.None);

        // Assert
        await collection.Received(1).ReplaceOneAsync(
            Arg.Any<FilterDefinition<Product>>(),
            product,
            Arg.Is<ReplaceOptions>(o => o.IsUpsert),
            CancellationToken.None);
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnTrue_WhenDeletedCountIsPositive()
    {
        // Arrange
        var database = Substitute.For<IMongoDatabase>();
        var collection = Substitute.For<IMongoCollection<Product>>();
        database.GetCollection<Product>("Products").Returns(collection);
        var deleteResult = Substitute.For<DeleteResult>();
        deleteResult.DeletedCount.Returns(1);
        collection.DeleteOneAsync(Arg.Any<FilterDefinition<Product>>(), CancellationToken.None)
            .Returns(deleteResult);
        var repository = new ProductsRepository(database);
        var id = ObjectId.GenerateNewId();

        // Act
        var deleted = await repository.DeleteAsync(id, CancellationToken.None);

        // Assert
        deleted.ShouldBeTrue();
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnFalse_WhenDeletedCountIsZero()
    {
        // Arrange
        var database = Substitute.For<IMongoDatabase>();
        var collection = Substitute.For<IMongoCollection<Product>>();
        database.GetCollection<Product>("Products").Returns(collection);
        var deleteResult = Substitute.For<DeleteResult>();
        deleteResult.DeletedCount.Returns(0);
        collection.DeleteOneAsync(Arg.Any<FilterDefinition<Product>>(), CancellationToken.None)
            .Returns(deleteResult);
        var repository = new ProductsRepository(database);
        var id = ObjectId.GenerateNewId();

        // Act
        var deleted = await repository.DeleteAsync(id, CancellationToken.None);

        // Assert
        deleted.ShouldBeFalse();
    }
}
