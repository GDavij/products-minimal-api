using minimal_products_api.Models;
using MongoDB.Driver;

namespace minimal_products_api.DataAccess.Repositories;

public sealed class ProductsRepository(IMongoDatabase db)
    : BaseRepository<Product>(db, "Products"), IProductsRepository;
