# tallertechnologies

Simple REST API for product management with JWT authentication, SQLite persistence, migrations, tests, and layered organization following the `IDesign` style:

- `Product.Host`: API host and application startup
- `Product.Manager`: business rules, DTOs, contracts, and services
- `Product.Access`: data access, EF Core context, and repositories
- `Product.Domain`: entities and core domain types
- `Product.Tests`: unit tests

## Authentication

JWT authentication is enabled for protected endpoints.

- Register a user on `POST /api/auth/register`
- Or authenticate on `POST /api/auth/login`
- Use the returned token in protected requests with `Authorization: Bearer <token>`

If you are testing in Swagger, paste only the token value in the `Authorize` dialog.

## Database

The project uses SQLite.

- Development database: `Product.Host/product.dev.db`
- Default database: `Product.Host/product.db`

Migrations are applied automatically when the API starts.

## Architecture

The project is organized with the following responsibilities:

- `Host`: HTTP pipeline, middleware, authentication, Swagger, startup
- `Manager`: application services, DTOs, exceptions, and repository/service contracts
- `Access`: EF Core mappings, database context, migrations and repository implementations
- `Domain`: entities shared by the other layers

## Tests

The solution contains unit tests for:

- `ProductService`
- `AuthService`

## Soft Delete

Products use soft delete through the `IsActive` property.

When a product is deleted, it is no longer returned by listing and lookup endpoints.
