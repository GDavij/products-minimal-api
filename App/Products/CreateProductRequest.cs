namespace minimal_products_api.App.Products;

public sealed record CreateProductRequest(
    string Name,
    string? Description,
    decimal Price,
    string Category);
