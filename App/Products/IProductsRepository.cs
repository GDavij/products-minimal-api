using minimal_products_api.Models;
using MongoDB.Bson;

namespace minimal_products_api.DataAccess.Repositories;

public interface IProductsRepository
{
    Task<Product?> GetByIdAsync(ObjectId id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Product>> GetTopAsync(int top, CancellationToken cancellationToken = default);
    Task SaveAsync(Product entity, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(ObjectId id, CancellationToken cancellationToken = default);
}
