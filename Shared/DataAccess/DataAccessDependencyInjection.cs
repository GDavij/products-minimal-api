using minimal_products_api.DataAccess.Repositories;
using MongoDB.Driver;

namespace minimal_products_api.DataAccess;

public static class DataAccessDependencyInjection
{
    public static IServiceCollection AddDataAccess(this IServiceCollection services, IConfiguration configuration)
    {
        var mongoDbConnection = configuration.GetConnectionString("MongoDb") ?? "mongodb://localhost:27017";
        services.AddScoped<IMongoClient>(_ => new MongoClient(mongoDbConnection));
        services.AddScoped<IMongoDatabase>(sp => sp.GetRequiredService<IMongoClient>().GetDatabase("store"));
        services.AddScoped<IProductsRepository, ProductsRepository>();

        return services;
    }
}
