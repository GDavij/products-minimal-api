using minimal_products_api.Models;

namespace minimal_products_api.App.Products;

public sealed record ProductResponse(
    string Id,
    string Name,
    string? Description,
    decimal Price,
    string Category,
    DateTime CreatedAtUtc)
{
    public static ProductResponse FromEntity(Product product) =>
        new(
            product._id?.ToString() ?? string.Empty,
            product.Name,
            product.Description,
            product.Price,
            product.Category,
            product.CreatedAtUtc);
}
