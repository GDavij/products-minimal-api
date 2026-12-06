using MongoDB.Bson;

namespace minimal_products_api.Models;

public sealed class Product : IEntity
{
    public ObjectId? _id { get; init; }
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public decimal Price { get; private set; }
    public string Category { get; private set; } = string.Empty;
    public DateTime CreatedAtUtc { get; init; } = DateTime.UtcNow;

    private Product() { }

    public static Product Create(string name, string? description, decimal price, string category)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(category);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(price);

        return new Product
        {
            _id = ObjectId.GenerateNewId(),
            Name = name.Trim(),
            Description = description?.Trim(),
            Price = price,
            Category = category.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };
    }

    public void UpdateDetails(string name, string? description, decimal price, string category)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(category);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(price);

        Name = name.Trim();
        Description = description?.Trim();
        Price = price;
        Category = category.Trim();
    }
}
