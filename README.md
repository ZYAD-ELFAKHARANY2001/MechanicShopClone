# MechanicShop API

## Current Setup

The API is an ASP.NET Core `net10.0` application with Entity Framework Core and SQLite.

## How to Run the Project

### Prerequisites

- .NET 10 SDK
- PowerShell or another terminal

From the repository root, restore dependencies and build the solution:

```powershell
dotnet restore "MechanicShop.slnx"
dotnet build "MechanicShop.slnx"
```

Start the API:

```powershell
dotnet run --project "src/MechanicShop.Api/MechanicShop.Api.csproj"
```

To run the API using HTTPS, trust the local development certificate if needed, then start the `https` launch profile:

```powershell
dotnet dev-certs https --trust
dotnet run --project "src/MechanicShop.Api/MechanicShop.Api.csproj" --launch-profile https
```

The development database is created and seeded automatically on startup. Open the API in a browser or API client using one of these URLs:

Configured development URLs:

- HTTP: `http://localhost:5225`
- HTTPS: `https://localhost:7161`
- OpenAPI JSON: `http://localhost:5225/openapi/v1.json`
- Scalar API UI: `http://localhost:5225/scalar/v1`
- Swagger UI: `http://localhost:5225/swagger`

## Changes Made

### Development CORS configuration

Added `AppSettings` to `src/MechanicShop.Api/appsettings.Development.json`:

- Policy name: `Development`
- Allowed origins: `https://localhost:7161` and `http://localhost:5225`

This fixes startup failure caused by calling the CORS middleware with a missing policy name.

### Migration-based database initialization

Changed `ApplicationDbContextInitialiser.InitialiseAsync()` from `EnsureCreatedAsync()` to `MigrateAsync()`.

The application now applies pending EF Core migrations automatically during development startup. This keeps the SQLite schema and `__EFMigrationsHistory` table synchronized.

### SQLite database

The development connection string is:

```text
Data Source=Data/MechanicShop.db
```

The database file is created at:

```text
src/MechanicShop.Api/Data/MechanicShop.db
```

The development initializer also seeds roles, users, employees, customers, vehicles, repair tasks, parts, and work orders.

## Existing Migrations

The solution currently contains one migration:

```text
20260819224840_InitialSqlite
```

Migration files are located in:

```text
src/MechanicShop.Infrastructure/Data/Migrations/
```

The migration includes ASP.NET Identity tables and application tables such as customers, vehicles, employees, repair tasks, parts, work orders, invoices, and refresh tokens.

List migrations:

```powershell
dotnet ef migrations list `
  --project "src/MechanicShop.Infrastructure/MechanicShop.Infrastructure.csproj" `
  --startup-project "src/MechanicShop.Api/MechanicShop.Api.csproj" `
  --context AppDbContext
```

Apply all pending migrations:

```powershell
dotnet ef database update `
  --project "src/MechanicShop.Infrastructure/MechanicShop.Infrastructure.csproj" `
  --startup-project "src/MechanicShop.Api/MechanicShop.Api.csproj" `
  --context AppDbContext
```

## Creating Future Migrations

After changing an entity, relationship, or EF Core configuration:

```powershell
dotnet ef migrations add AddYourChange `
  --project "src/MechanicShop.Infrastructure/MechanicShop.Infrastructure.csproj" `
  --startup-project "src/MechanicShop.Api/MechanicShop.Api.csproj" `
  --context AppDbContext
```

Then apply the migration:

```powershell
dotnet ef database update `
  --project "src/MechanicShop.Infrastructure/MechanicShop.Infrastructure.csproj" `
  --startup-project "src/MechanicShop.Api/MechanicShop.Api.csproj" `
  --context AppDbContext
```

Do not use `EnsureCreated` for this database after migrations have been introduced.

## Resetting the Development Database

This permanently deletes local development data. Stop the API first, then run:

```powershell
Remove-Item "src/MechanicShop.Api/Data/MechanicShop.db" -Force
```

Start the API again. `MigrateAsync()` will recreate the schema and the development seed routine will insert sample data.

## Seeded Development Users

Manager:

```text
Email:    pm@localhost
Password: pm@localhost
Role:     Manager
```

Labor users:

```text
john.labor@localhost
peter.labor@localhost
kevin.labor@localhost
suzan.labor@localhost
```

Their development passwords are the same as their email addresses.

## Authentication Test

Generate a JWT access token:

```powershell
$token = Invoke-RestMethod `
  -Method Post `
  -Uri "http://localhost:5225/identity/token/generate" `
  -ContentType "application/json" `
  -Body '{"email":"pm@localhost","password":"pm@localhost"}'

$headers = @{
  Authorization = "Bearer $($token.accessToken)"
}
```

Test the current authenticated user:

```powershell
Invoke-RestMethod `
  -Uri "http://localhost:5225/identity/current-user/claims" `
  -Headers $headers
```

Refresh a token:

```powershell
Invoke-RestMethod `
  -Method Post `
  -Uri "http://localhost:5225/identity/token/refresh-token" `
  -ContentType "application/json" `
  -Body (ConvertTo-Json @{ refreshToken = $token.refreshToken })
```

## Endpoint Test Checklist

Use Scalar for interactive testing. Most `/api/v1` endpoints require a bearer token.

### Identity

```text
POST /identity/token/generate
POST /identity/token/refresh-token
GET  /identity/current-user/claims
```

### Settings

```text
GET /api/settings/operating-hours
```

### Customers

```text
GET    /api/v1/customers
GET    /api/v1/customers/{customerId}
POST   /api/v1/customers
PUT    /api/v1/customers/{customerId}
DELETE /api/v1/customers/{customerId}
```

### Repair tasks

```text
GET    /api/v1/repair-tasks
GET    /api/v1/repair-tasks/{repairTaskId}
POST   /api/v1/repair-tasks
PUT    /api/v1/repair-tasks/{repairTaskId}
DELETE /api/v1/repair-tasks/{repairTaskId}
```

### Labors

```text
GET /api/v1/labors
```

### Dashboard

```text
GET /api/v1/dashboard/stats
```

### Work orders

```text
GET    /api/v1/workorders?page=1&pageSize=10
GET    /api/v1/workorders/completed?page=1&pageSize=10
GET    /api/v1/workorders/{workOrderId}
POST   /api/v1/workorders
PUT    /api/v1/workorders/{workOrderId}/relocation
PUT    /api/v1/workorders/{workOrderId}/labor
PUT    /api/v1/workorders/{workOrderId}/state
PUT    /api/v1/workorders/{workOrderId}/repair-task
DELETE /api/v1/workorders/{workOrderId}
GET    /api/v1/workorders/schedule/{date}
```

The schedule request requires a time zone header:

```text
X-TimeZone: UTC
```

Example manager create-work-order body:

```json
{
  "spot": 0,
  "vehicleId": "61401e63-007b-4b1c-8914-9eb6e9bd95c5",
  "repairTaskIds": [
    "616aebb1-d515-4b40-8d47-8d5c0b67a313"
  ],
  "laborId": "b6327240-0aea-46fc-863a-777fc4e42560",
  "startAtUtc": "2026-08-26T14:00:00Z"
}
```

### Invoices

```text
POST /api/v1/invoices/workorders/{workOrderId}
GET  /api/v1/invoices/{invoiceId}
GET  /api/v1/invoices/{invoiceId}/pdf
```

## Verified Status

- Infrastructure project builds successfully.
- Migration `20260819224840_InitialSqlite` is discoverable.
- SQLite database is created during API startup.
- OpenAPI endpoint returns `200 OK`.
- JWT generation works with the seeded manager.
- Settings and customer endpoints return successfully.

## Known Issue

`GET /api/v1/workorders` currently returns HTTP `500` because the query orders directly by a `DateTimeOffset` expression, which SQLite does not support in `ORDER BY`. The error is:

```text
SQLite does not support expressions of type 'DateTimeOffset' in ORDER BY clauses.
```

The work-order query should convert the date value to a SQLite-supported representation, or order the results after materializing them.

## Package Warnings

The build currently reports existing package warnings for:

- Vulnerable `SQLitePCLRaw.lib.e_sqlite3`
- Vulnerable `System.Security.Cryptography.Xml`
- Vulnerable OpenTelemetry packages
- Package versions resolved above the requested versions for Scalar and Prometheus exporter

These warnings are separate from the SQLite migration setup.
