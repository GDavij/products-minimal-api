using minimal_products_api.Models;
using MongoDB.Bson;
using MongoDB.Driver;

namespace minimal_products_api.DataAccess.Repositories;

public abstract class BaseRepository<T>
    where T : IEntity
{
    private readonly IMongoCollection<T> _collection;

    protected BaseRepository(IMongoDatabase db, string collectionName)
    {
        ArgumentNullException.ThrowIfNull(db);
        ArgumentException.ThrowIfNullOrWhiteSpace(collectionName);
        _collection = db.GetCollection<T>(collectionName);
    }

    public virtual async Task<T?> GetByIdAsync(ObjectId id, CancellationToken cancellationToken = default)
    {
        var cursor = await _collection.FindAsync(
            x => x._id == id,
            new FindOptions<T> { Limit = 1 },
            cancellationToken);

        return await cursor.FirstOrDefaultAsync(cancellationToken);
    }

    public virtual async Task<IReadOnlyList<T>> GetTopAsync(int top, CancellationToken cancellationToken = default)
    {
        var limit = Math.Clamp(top, 1, 100);
        var cursor = await _collection.FindAsync(
            Builders<T>.Filter.Empty,
            new FindOptions<T> { Limit = limit },
            cancellationToken);

        return await cursor.ToListAsync(cancellationToken);
    }

    public virtual Task SaveAsync(T entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);

        if (entity._id is null)
        {
            return _collection.InsertOneAsync(entity, cancellationToken: cancellationToken);
        }

        return _collection.ReplaceOneAsync(
            x => x._id == entity._id,
            entity,
            new ReplaceOptions { IsUpsert = true },
            cancellationToken);
    }

    public virtual async Task<bool> DeleteAsync(ObjectId id, CancellationToken cancellationToken = default)
    {
        var result = await _collection.DeleteOneAsync(x => x._id == id, cancellationToken);
        return result.DeletedCount > 0;
    }
}
