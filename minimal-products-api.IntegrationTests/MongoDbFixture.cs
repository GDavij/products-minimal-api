using Testcontainers.MongoDb;

namespace minimal_products_api.IntegrationTests;

public sealed class MongoDbFixture : IAsyncLifetime
{
    // MongoDB 8.0 LTS (EOL 2029-10-31), SSPL v1 — used only as an ephemeral test container.
    public const string MongoImage =
        "mongo:8.0.38@sha256:9441accde1ef1963cd2c03f8b375d0e68fd0eec1ee087fb5735a4a688023e4f4";

    private readonly MongoDbContainer _container = new MongoDbBuilder(MongoImage).Build();

    public string ConnectionString => _container.GetConnectionString();

    public Task InitializeAsync() => _container.StartAsync();

    public Task DisposeAsync() => _container.DisposeAsync().AsTask();
}

[CollectionDefinition(Name)]
public sealed class MongoDbCollection : ICollectionFixture<MongoDbFixture>
{
    public const string Name = "MongoDb";
}
