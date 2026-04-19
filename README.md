# InvoiceApp API

A layered ASP.NET Core Web API for managing invoices, draft invoices, updates, deletes, and status transitions.

## Tech Stack

- .NET `10.0` (`net10.0`)
- ASP.NET Core Web API
- Entity Framework Core (SQL Server)
- Scalar API reference UI + OpenAPI

## Solution Structure

- `InvoiceApp.Api` - API host, controllers, EF Core DbContext, startup config
- `InvoiceApp.Application` - models, DTOs, mapping logic
- `InvoiceApp.Domain` - domain enums (for example `InvoiceStatus`)

## Prerequisites

- .NET SDK 10
- SQL Server instance
- A valid connection string in `InvoiceApp.Api/appsettings.json` under `ConnectionStrings:DefaultConnection`

> Note: The current `appsettings.json` contains a local SQL login sample. Replace it with your own credentials/environment values before sharing or deploying.

## Configuration

Set the connection string in:

- `InvoiceApp.Api/appsettings.json`

Example shape:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "<your-sql-server-connection-string>"
  }
}
```

## Run the API

From the solution root (`InvoiceApp/`):

```zsh
dotnet restore
dotnet build
dotnet run --project InvoiceApp.Api
```

Development launch profiles currently expose:

- `http://localhost:5146`
- `https://localhost:7164`

API docs UI opens at `/scalar` in Development.

## Database Migrations

The API currently applies pending migrations automatically at startup in `Program.cs` via `MigrateAsync()`.

If you need to create a new migration manually:

```zsh
dotnet ef migrations add <MigrationName> --project InvoiceApp.Api --startup-project InvoiceApp.Api
```

If you need to apply migrations manually:

```zsh
dotnet ef database update --project InvoiceApp.Api --startup-project InvoiceApp.Api
```

## Invoice Status

`InvoiceStatus` values in `InvoiceApp.Domain/Enums/InvoiceStatus.cs`:

- `Draft = 0`
- `Pending = 1`
- `Paid = 2`

## API Endpoints

Base controller route: `api/invoices`

### Invoices

- `GET /api/invoices` - Get all invoices
- `GET /api/invoices/{id}` - Get invoice by id (`Guid`)
- `POST /api/invoices` - Create invoice (saved as `Pending` in controller)
- `DELETE /api/invoices/{id}` - Delete invoice
- `PUT /api/invoices/{id}/mark-paid` - Mark invoice as paid

### Additional Absolute Routes

These are currently defined as absolute routes in the controller:

- `POST /api/draft` - Create draft invoice
- `PUT /api/update` - Update invoice (method also takes `id`, but route is absolute)

> Note: `PUT /api/update` is currently not using `id` in the URL path. If you want cleaner REST semantics, consider `PUT /api/invoices/{id}`.

## Response Pattern

Most endpoints return a wrapped response model (`ApiResponse<T>`) with success/error metadata and payload.

## Next Improvements (Recommended)

- Normalize absolute routes (`/api/draft`, `/api/update`) to be under `api/invoices/...`
- Add authentication/authorization if needed
- Add unit tests for mapper and controller paths
- Add validation rules for draft vs non-draft flows

