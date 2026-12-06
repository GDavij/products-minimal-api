using MongoDB.Bson;

namespace minimal_products_api.Models;

public sealed class Category : IEntity
{
    public ObjectId? _id { get; init; }
    public string Name { get; private set; } = string.Empty;

    private Category() { }

    public static Category Create(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        return new Category
        {
            _id = ObjectId.GenerateNewId(),
            Name = name.Trim()
        };
    }
}
