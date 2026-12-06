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
├── minimal-products-api.IntegrationTests/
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

### Unit & Endpoint Tests (Offline)

Unit and endpoint tests in `minimal-products-api.Tests` substitute `IProductsRepository` and `IMongoDatabase` with `NSubstitute` and run deterministically offline without a running MongoDB instance:

```bash
dotnet build minimal-products-api.sln -c Release -warnaserror
dotnet test minimal-products-api.Tests/minimal-products-api.Tests.csproj --no-build -c Release --collect:"XPlat Code Coverage"
```

### Integration Tests (Testcontainers MongoDB)

Integration tests in `minimal-products-api.IntegrationTests` run against a real MongoDB container via `Testcontainers.MongoDb` 4.17.0 (requires Docker or a compatible container runtime):

```bash
dotnet test minimal-products-api.IntegrationTests/minimal-products-api.IntegrationTests.csproj -c Release --collect:"XPlat Code Coverage"
```

- **Pinned MongoDB image:** `mongo:8.0.38@sha256:9441accde1ef1963cd2c03f8b375d0e68fd0eec1ee087fb5735a4a688023e4f4` (MongoDB 8.0 LTS, supported until October 31, 2029).
- **License note:** MongoDB Server 8.0 is licensed under **SSPL v1**, which is acceptable here because it is used only as an ephemeral local/CI test container and is not redistributed or offered as a managed service.

## CI Pipeline

The GitHub Actions workflow (`.github/workflows/ci.yml`) runs with least-privilege `contents: read` permissions:

1. **`build-test`**: Restores, builds `minimal-products-api.sln` with `-warnaserror`, runs offline unit tests with `XPlat Code Coverage`, audits NuGet dependencies (`--vulnerable --include-transitive`), and uploads `test-and-coverage`.
2. **`integration`**: Runs `minimal-products-api.IntegrationTests` against `mongo:8.0.38` via Testcontainers and uploads `integration-test-and-coverage`.
3. **`docker-build`**: Builds the digest-pinned `Dockerfile` (`mcr.microsoft.com/dotnet/aspnet:10.0` and `mcr.microsoft.com/dotnet/sdk:10.0`) and runs a Trivy vulnerability scan (`docker-image-scan` artifact).
4. **`dependency-review`**: Runs `actions/dependency-review-action` on pull requests (`fail-on-severity: high`).

## Performance Scenario Decision

No synthetic performance benchmark is published in CI for this service at its current scope:

- The API exposes four simple CRUD endpoints (`/products`), with `GET /products?limit=20` clamped to `1..100` in `BaseRepository.GetTopAsync` and executed as a single bounded `FindAsync` query.
- Without custom aggregations, multi-collection joins, or compute-heavy transformations, CI runner loopback/container IPC jitter outweighs any meaningful regression signal.
- If future endpoints introduce filtering, sorting, or pagination over large seeded collections, a dedicated benchmark against indexed queries should be added.
