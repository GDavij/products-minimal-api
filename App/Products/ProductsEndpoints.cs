using minimal_products_api.App.Products;
using minimal_products_api.DataAccess.Repositories;
using minimal_products_api.Models;
using MongoDB.Bson;

namespace minimal_products_api.Endpoints;

public static class ProductsEndpoints
{
    public static WebApplication MapProductEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/products")
            .WithTags("Products");

        group.MapGet("/", async (
                IProductsRepository repository,
                int? limit,
                CancellationToken cancellationToken) =>
            {
                var products = await repository.GetTopAsync(limit ?? 20, cancellationToken);
                var response = products.Select(ProductResponse.FromEntity).ToList();
                return TypedResults.Ok(response);
            })
            .WithName("ListProducts")
            .WithDescription("Lists products from the Products collection in MongoDB.");

        group.MapGet("/{id}", async (
                string id,
                IProductsRepository repository,
                CancellationToken cancellationToken) =>
            {
                if (!ObjectId.TryParse(id, out var objectId))
                {
                    return Results.ValidationProblem(new Dictionary<string, string[]>
                    {
                        ["id"] = ["Invalid MongoDB ObjectId format."]
                    });
                }

                var product = await repository.GetByIdAsync(objectId, cancellationToken);
                return product is null
                    ? TypedResults.NotFound()
                    : TypedResults.Ok(ProductResponse.FromEntity(product));
            })
            .WithName("GetProductById")
            .WithDescription("Gets a single product by its MongoDB ObjectId.");

        group.MapPost("/", async (
                CreateProductRequest request,
                IProductsRepository repository,
                CancellationToken cancellationToken) =>
            {
                var errors = ValidateRequest(request);
                if (errors.Count > 0)
                {
                    return Results.ValidationProblem(errors);
                }

                var product = Product.Create(request.Name, request.Description, request.Price, request.Category);
                await repository.SaveAsync(product, cancellationToken);

                var response = ProductResponse.FromEntity(product);
                return TypedResults.Created($"/products/{response.Id}", response);
            })
            .WithName("CreateProduct")
            .WithDescription("Creates a new product in the Products collection in MongoDB.");

        group.MapDelete("/{id}", async (
                string id,
                IProductsRepository repository,
                CancellationToken cancellationToken) =>
            {
                if (!ObjectId.TryParse(id, out var objectId))
                {
                    return Results.ValidationProblem(new Dictionary<string, string[]>
                    {
                        ["id"] = ["Invalid MongoDB ObjectId format."]
                    });
                }

                var deleted = await repository.DeleteAsync(objectId, cancellationToken);
                return deleted ? TypedResults.NoContent() : TypedResults.NotFound();
            })
            .WithName("DeleteProduct")
            .WithDescription("Deletes a product by its MongoDB ObjectId.");

        return app;
    }

    private static Dictionary<string, string[]> ValidateRequest(CreateProductRequest request)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            errors[nameof(request.Name)] = ["Product name is required."];
        }

        if (string.IsNullOrWhiteSpace(request.Category))
        {
            errors[nameof(request.Category)] = ["Product category is required."];
        }

        if (request.Price <= 0)
        {
            errors[nameof(request.Price)] = ["Product price must be greater than zero."];
        }

        return errors;
    }
}
