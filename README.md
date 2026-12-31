# Commerce Platform - Technical Architecture & Developer Handbook

> Technical reference for the Commerce Platform codebase.
> This document describes the current architecture, domain model, application flow, persistence design, testing strategy, and operational setup.

---

## Table of Contents

1. [Overview](#1-overview)
2. [Technology Stack](#2-technology-stack)
3. [Solution Structure](#3-solution-structure)
4. [Architecture and Layering](#4-architecture-and-layering)
5. [Domain Model (DDD)](#5-domain-model-ddd)
6. [Result Pattern and Error Handling](#6-result-pattern-and-error-handling)
7. [Application Layer (Use Cases)](#7-application-layer-use-cases)
8. [API Layer](#8-api-layer)
9. [Persistence (EF Core)](#9-persistence-ef-core)
10. [Testing Strategy](#10-testing-strategy)
11. [Setup and Run](#11-setup-and-run)
12. [Case Study: DbUpdateConcurrencyException (Resolved)](#12-case-study-dbupdateconcurrencyexception-resolved)
13. [Case Study: Transaction Isolation in Integration Tests](#13-case-study-transaction-isolation-in-integration-tests)
14. [Roadmap](#14-roadmap)

---

## 1. Overview

**Commerce Platform** is a .NET 9 modular-monolith backend focused on the **Catalogue** bounded context.

The current implementation covers:
- Company management (create/read/update/activate/deactivate).
- Product management (create/read/list/update/activate/deactivate).
- Product variant creation (SKU + price) under a product aggregate.
- Product image upload, retrieval (presigned URL), primary-image selection, and deletion.
- Domain validation with a Result/Error model (no exception-based business flow in handlers).
- EF Core persistence with SQL Server.
- Unit and integration tests (integration tests run against a real SQL Server container via Testcontainers).

Modules such as Orders, Inventory, Customers/Billing, and Authentication are not implemented yet.

### Architectural style

The solution follows a **modular monolith + Clean Architecture** approach:
- Single deployable API (CommercePlatform.Api).
- Bounded-context-oriented code (Catalogue.*).
- Domain rules isolated from infrastructure concerns.
- Application use cases orchestrate domain + persistence through abstractions.

---

## 2. Technology Stack

- **Runtime:** .NET 9 (
et9.0)
- **Language:** C# (nullable reference types enabled)
- **API:** ASP.NET Core Web API + OpenAPI/Scalar (development)
- **ORM:** Entity Framework Core 9
- **Database:** Microsoft SQL Server 2022
- **Storage:** Local file storage and MinIO (S3-compatible), selected by configuration
- **Validation/mediator libraries present:** FluentValidation / MediatR packages are referenced, but current handlers are explicit application services registered in DI
- **Testing:** xUnit, Moq, coverlet, Testcontainers (MsSql)

---

## 3. Solution Structure

`	ext
CommercePlatform.sln
|-- CommercePlatform.Api/                 # ASP.NET Core API (controllers, DI composition)
|-- Catalogue.Domaine/                    # Domain model, value objects, domain errors, Result
|-- Catalogue.Application/                # Use cases (commands/queries), abstractions, app errors
|-- Catalogue.Infrastructure/             # EF Core DbContext, repositories, queries, storage
|-- Catalogue.Tests/                      # Unit + integration tests
|-- docker-compose.yml                    # Local SQL Server container
-- README.md
`

### Catalogue module (current)

`	ext
Catalogue
|-- Domain
|   |-- Entities: Company, Product, ProductVariant, ProductImage
|   |-- ValueObjects: Money, Sku
|   |-- Errors: CompanyErrors, ProductErrors, ProductImageErrors, ProductVariantErrors
|   -- Common/Results: Result, Result<T>, Error
|-- Application
|   |-- Companies (commands + queries)
|   |-- Products (commands + queries)
|   |-- ProductVariants (create command)
|   |-- ProductImage (upload/get/delete)
|   |-- Common abstractions (repositories, queries, UoW, storage)
|   -- Common/Errors (application-level errors)
|-- Infrastructure
|   |-- CatalogueDbContext + EF configurations
|   |-- Repositories / Queries / UnitOfWork
|   -- Storage (Local / MinIO)
-- API
    -- Controllers: CompanyController, ProductController, UploadImagesController
`

---

## 4. Architecture and Layering

### Dependency direction

`	ext
CommercePlatform.Api  -->  Catalogue.Application  -->  Catalogue.Domaine
        |                         ^
        |                         |
        +------------------>  Catalogue.Infrastructure
`

- **Domain** has no dependency on Application/Infrastructure/API.
- **Application** depends on Domain and defines abstractions (repositories, queries, storage, unit of work).
- **Infrastructure** implements Application abstractions and depends on EF Core / SQL Server / MinIO.
- **API** composes dependencies and exposes HTTP endpoints.

### Responsibilities

| Layer | Responsibility | Must not do |
|---|---|---|
| Domain | Entities, value objects, invariants, domain errors, state transitions | SQL/EF, HTTP, file IO |
| Application | Use-case orchestration, transaction boundary (SaveChanges), mapping to DTOs/results | Direct EF/SQL, HTTP concerns |
| Infrastructure | DbContext, EF mappings, repository/query implementations, storage adapters | Business decisions |
| API | HTTP contract, routing, status-code mapping, DI wiring | Business rules/data access logic |

---

## 5. Domain Model (DDD)

### Entities and aggregate

- **Company**: owns company identity/status.
- **Product** (aggregate root): owns product state, variants, and images.
- **ProductVariant**: child entity (price + SKU) created through the product aggregate.
- **ProductImage**: child entity managed by product (primary-image rules, max images).

### Value objects

- **Money**: validates non-negative price.
- **Sku**: validates format and normalizes value (trim/uppercase).

> Note: Money and Sku currently throw ArgumentException for invalid input; application handlers convert these to Result failures where appropriate.

### Invariants enforced in domain

- Product/Company name and product description are required.
- Company/Product IDs must be valid when required.
- Product cannot accept variants when inactive.
- Product image count is limited (max 5).
- Only one primary image; primary image cannot be deleted.
- Domain state transitions return Result/Result<T>.

### Factory methods

Entities expose static Create(...) factory methods returning Result<T> (e.g. Product.Create(...), Company.Create(...)) and private constructors. EF Core uses private parameterless constructors for materialization.

---

## 6. Result Pattern and Error Handling

The codebase uses a lightweight Result pattern instead of throwing exceptions for expected business/validation failures.

### Core types (`Catalogue.Domaine/Common/Results/Result.cs`)

- `Result` — success/failure for commands with no return value.
- `Result<T>` — success/failure carrying a value.
- `Error` — `record Error(string Code, string Message)`.

Key members:
- `Result.Success()` / `Result.Fail(error)`
- `Result<T>.Success(value)` / `Result<T>.Fail(error)`
- `Match(...)` for mapping outcomes:
  - `Result.Match<TOut>(Func<TOut> onSuccess, Func<Error, TOut> onFailure)`
  - `Result<T>.Match<TOut>(Func<T, TOut> onSuccess, Func<Error, TOut> onFailure)`

### Domain errors (static fields vs factory methods)

Domain errors are centralized on static classes, with a hybrid model:

- **Fixed-message errors** are `public static readonly Error` fields:
  - `CompanyErrors.NameRequired`, `CompanyErrors.AlreadyActivated`, `CompanyErrors.AlreadyDeactivated`
  - `ProductErrors.NameRequired`, `ProductErrors.CompanyIdEmpty`, `ProductErrors.Inactive`, `ProductErrors.MaxImagesReached`, ...
  - `ProductImageErrors.ProductIdEmpty`, `ProductImageErrors.FileKeyRequired`, ...
  - `ProductVariantErrors.ProductIdEmpty`, `ProductVariantErrors.PriceRequired`, `ProductVariantErrors.SkuRequired`
- **Dynamic-message errors** (containing runtime data such as IDs, SKU, or validation messages) are `public static Error` factory methods:
  - `CompanyErrors.NotFound(Guid id)` / `ProductErrors.NotFound(Guid id)`
  - `ProductImageErrors.NotFound(Guid imageId)` / `ProductImageErrors.PrimaryCannotBeDeleted(Guid imageId)`
  - `ProductVariantErrors.InvalidInput(string message)` / `ProductVariantErrors.SkuConflict(string sku, Guid productId)`

This keeps error codes stable while preserving contextual details in error messages where useful.

### Application-level errors

Application-specific validation errors follow the same approach:

- Fixed messages (`static readonly` fields / properties): `GetProductsErrors.InvalidPageNumber` / `InvalidPageSize`, `GetCompaniesErrors.InvalidPageNumber` / `InvalidPageSize`, `ProductImageErrors.UnsupportedExtension` / `InvalidPresignedUrl`
- Dynamic message (method): `Common.Errors.ProductImageErrors.InvalidImage(string message)` (carries file validation exception message)

> Note: there are two `ProductImageErrors` classes (Domain and Application). In code that uses both, an alias is used (e.g. `AppProductImageErrors`).

### API mapping

Controllers map Result to HTTP responses using Match(...) and a switch on Error.Code (returning { code, message }).
Typical mapping:
- *.NotFound -> 404 Not Found
- conflict/state errors (e.g. *.AlreadyActivated, *.AlreadyInactive, *.MaxImagesReached, ProductImage.PrimaryCannotBeDeleted, ProductVariant.Sku.Conflict) -> 409 Conflict
- validation/input errors -> 400 Bad Request
- success -> 200 OK / 201 Created / 204 No Content depending on endpoint

A shared ResultMappingExtensions.ToActionResult() also exists in the API for centralized mapping.

---

## 7. Application Layer (Use Cases)

Application handlers are explicit classes (constructor-injected) registered in DI. They orchestrate repositories/queries, domain operations, and IUnitOfWork.

### Command/query examples

**Commands (write):**
- CreateCompanyHandler, UpdateCompanyHandler, ActivateCompanyHandler, DeactivateCompanyHandler, DeleteCompanyHandler
- CreateProductHandler, UpdateProductHandler, ActivateProductHandler, DesactivateProductHandler
- CreateProductVariantHandler
- AddProductImageHandler, SetPrimaryImageHandler, DeleteProductImageHandler

**Queries (read):**
- GetCompanyByIdHandler, GetCompaniesHandler
- GetProductByIdHandler, GetProductsHandler
- GetProductImageByIdHandler

### Typical handler flow

`csharp
public async Task<Result> Handle(ActivateProductCommand command, CancellationToken ct)
{
    var product = await _productRepository.GetProductByIdAsync(command.Id, ct);
    if (product is null)
        return Result.Fail(ProductErrors.NotFound);

    var result = product.ActivateProduct();
    if (result.IsFailure)
        return result;

    await _unitOfWork.SaveChangesAsync(ct);
    return Result.Success();
}
`

### CreateProductVariant flow (important)

1. Validate/construct value objects (Money, Sku).
2. Load product aggregate from repository (tracked).
3. Check SKU uniqueness for the product (IProductVariantRepository.ExistsSkuForProductAsync).
4. Call product.AddProductVariant(price, sku) (aggregate enforces invariants).
5. Persist with IUnitOfWork.SaveChangesAsync().

This keeps invariant enforcement in the domain while the application layer controls orchestration and persistence.

---

## 8. API Layer

### Controllers

- CompanyController (/api/Company)
- ProductController (/api/Product)
- UploadImagesController (/api/UploadImages)

### Example endpoint (Match + switch)

`csharp
[HttpPatch("{id}/activate")]
public async Task<ActionResult> Activate(Guid id, CancellationToken ct)
{
    var command = new ActivateCompanyCommand(id);
    var result = await _activateCompanyHandler.Handle(command, ct);

    return result.Match<ActionResult>(
        () => NoContent(),
        err => err.Code switch
        {
            "Company.NotFound" => NotFound(new { err.Code, err.Message }),
            "Company.AlreadyActivated" => Conflict(new { err.Code, err.Message }),
            _ => BadRequest(new { err.Code, err.Message })
        });
}
`

### DI composition (CommercePlatform.Api/Program.cs)

- Registers CatalogueDbContext (SQL Server).
- Registers repositories, queries, handlers, storage services, MinIO client, and options.
- Maps controllers and (in Development) OpenAPI + Scalar UI.

---

## 9. Persistence (EF Core)

### DbContext

Catalogue.Infrastructure.Persistence.CatalogueDbContext exposes:
- Companies
- Products
- ProductVariants
- ProductImages

Configurations are applied via:

`csharp
modelBuilder.ApplyConfigurationsFromAssembly(typeof(CatalogueDbContext).Assembly);
`

### Mapping highlights

- Entity configurations are defined with Fluent API (IEntityTypeConfiguration<T>).
- Value objects are mapped with conversions (Money, Sku).
- Aggregate collections are exposed as read-only and backed by private fields (EF uses backing fields).
- Product/ProductVariant identity is generated in domain constructors; mappings explicitly configure IDs as not database-generated (ValueGeneratedNever()).

### Repository + Unit of Work

- Repositories are interfaces in Application and implemented in Infrastructure.
- IUnitOfWork.SaveChangesAsync() delegates to DbContext.SaveChangesAsync().
- Repositories and UoW share the same scoped DbContext instance per request.

### Storage

Image content is stored through IFileStorage implementations:
- LocalFileStorage
- MinioFileStorage

IFileStorageResolver selects the configured strategy.

---

## 10. Testing Strategy

### Test project

Catalogue.Tests contains:
- **Domain unit tests** (entities/value objects)
- **Application unit tests** (handlers with Moq)
- **Infrastructure integration tests** (repositories/queries/EF mappings)
- **Use-case integration tests** (handlers against real SQL Server)

### Unit tests

Unit tests validate:
- domain invariants and state transitions
- handler orchestration (repository/UoW interactions)
- Result success/failure behavior and error codes

### Integration tests (real SQL Server)

Integration tests use CatalogueDatabaseFixture (Testcontainers + EF migrations):
- starts a SQL Server container
- applies migrations
- creates DbContexts for tests
- supports transaction-isolated test execution

> Integration tests require Docker to be running.

### Commands

`ash
# Unit + integration tests (Docker required for integration tests)
dotnet test Catalogue.Tests/Catalogue.Tests.csproj

# Unit/domain-focused subset
dotnet test Catalogue.Tests/Catalogue.Tests.csproj --filter "FullyQualifiedName~Catalogue.Tests.Application|FullyQualifiedName~Catalogue.Tests.Domaine"
`

---

## 11. Setup and Run

### Prerequisites

- .NET 9 SDK
- Docker Desktop / Docker Engine

### 1) Start SQL Server (local dev)

`ash
docker compose up -d
`

docker-compose.yml starts mcr.microsoft.com/mssql/server:2022-latest on port 1433.

### 2) Configure connection strings / options

Set the API connection string (catalogueConnectionString) and storage options in configuration (user-secrets or environment-specific settings). Example shape:

`json
{
  "ConnectionStrings": {
    "catalogueConnectionString": "Server=localhost,1433;Database=CommerceCatalogue;User Id=sa;Password=Your_password123!;TrustServerCertificate=True"
  }
}
`

Also configure image storage options/MinIO settings as required by your environment (ImageStorage, ImageStorageRules, MinioStorage, Storage).

### 3) Restore, build, run

`ash
dotnet restore CommercePlatform.sln
dotnet build CommercePlatform.sln -c Debug
dotnet run --project CommercePlatform.Api/CommercePlatform.Api.csproj
`

In Development, OpenAPI/Scalar endpoints are mapped by the API.

### 4) EF Core migrations

`ash
# add migration
 dotnet ef migrations add <MigrationName> \
  --project Catalogue.Infrastructure \
  --startup-project CommercePlatform.Api

# apply migrations
 dotnet ef database update \
  --project Catalogue.Infrastructure \
  --startup-project CommercePlatform.Api
`

---

## 12. Case Study: DbUpdateConcurrencyException (Resolved)

### Symptom

A concurrency exception occurred when adding a ProductVariant through the product aggregate.

### Root cause

- Domain constructors generate IDs (Guid.NewGuid()).
- EF Core may infer ValueGeneratedOnAdd() for GUID keys by convention.
- When a child entity with a pre-set ID was attached through aggregate navigation, EF could treat it as Modified instead of Added, issuing UPDATE for a row that did not exist.

### Fix

Explicitly configure domain-generated IDs:

`csharp
builder.Property(v => v.Id).ValueGeneratedNever();
`

(and same principle for other domain-generated keys where applicable).

### Lesson

When IDs are generated in the domain, EF key generation must be configured explicitly to match that ownership.

---

## 13. Case Study: Transaction Isolation in Integration Tests

Integration tests use transactions to keep the database clean.

A common pitfall is verifying writes with the same DbContext instance (which can return tracked entities from memory). To validate actual SQL persistence while keeping isolation:

1. Start a transaction on context1.
2. Perform write operations with context1.
3. Create context2 using the same DB connection.
4. Enlist context2 in the same transaction (UseTransactionAsync).
5. Query/assert using context2.
6. Roll back the transaction.

This pattern validates real persistence behavior without leaking test data.

---

## 14. Roadmap

- Add authentication/authorization.
- Add pagination/filtering enhancements and richer query contracts.
- Add dedicated API error middleware / ProblemDetails standardization (while preserving domain error codes).
- Extend domain model (categories, inventory, orders, customers).
- Improve observability (structured logs, tracing).
- Add CI pipeline for build + tests (unit and integration).

---

## Notes

- The codebase currently contains some legacy naming (Desactivate vs Deactivate) kept for compatibility in existing types/endpoints.
- Integration tests depend on Docker/Testcontainers and may fail if Docker is not running.
