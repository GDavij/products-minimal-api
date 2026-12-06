# Products Minimal API

ASP.NET Core 10 Minimal API backed by MongoDB with OpenAPI and Scalar API documentation.

## Stack & Structure

- **Runtime:** .NET 10 (`net10.0`)
- **Database:** MongoDB (`MongoDB.Driver`) via `BaseRepository<T>` and `IProductsRepository`
- **API Docs:** `Microsoft.AspNetCore.OpenApi` + `Scalar.AspNetCore` (`/docs` in `Development`)
- **Tests:** `minimal-products-api.Tests` (xUnit, Shouldly, NSubstitute, `WebApplicationFactory<Program>`)

```text
├── App/Products/
│   ├── CreateProductRequest.cs
│   ├── IProductsRepository.cs
│   ├── ProductResponse.cs
│   ├── ProductsEndpoints.cs
│   └── ProductsRepository.cs
├── Models/
│   ├── Category.cs
│   ├── IEntity.cs
│   └── Product.cs
├── Shared/DataAccess/
│   ├── DataAccessDependencyInjection.cs
│   └── Repositories/BaseRepository.cs
├── minimal-products-api.Tests/
├── Dockerfile
└── Program.cs
```

## Endpoints

| Method | Route | Description |
| :--- | :--- | :--- |
| `GET` | `/products?limit=20` | Lists up to `limit` products (clamped `1..100`) |
| `GET` | `/products/{id}` | Gets a product by MongoDB `ObjectId` |
| `POST` | `/products` | Validates and creates a product (`Name`, `Description`, `Price`, `Category`) |
| `DELETE` | `/products/{id}` | Deletes a product by MongoDB `ObjectId` |

## Running Locally

Configure the MongoDB connection string via `ConnectionStrings:MongoDb` (for example with `dotnet user-secrets` or environment variables; defaults to `mongodb://localhost:27017` and database `store`):

```bash
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:MongoDb" "mongodb://localhost:27017"
dotnet run --project minimal-products-api.csproj
```

In `Development`, OpenAPI JSON is served at `/openapi/v1.json` and Scalar UI at `/docs`.

## Running Tests

Unit and endpoint tests substitute `IProductsRepository` and `IMongoDatabase` with `NSubstitute` and run deterministically offline without a running MongoDB instance:

```bash
dotnet build minimal-products-api.sln --no-incremental
dotnet test minimal-products-api.sln --no-build
```
