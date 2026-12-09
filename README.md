# AdventureWorks API

A RESTful ASP.NET Core Web API for browsing and creating products from the Microsoft AdventureWorks 2025 database.

## Features

- ASP.NET Core Web API targeting .NET 11
- Entity Framework Core with SQL Server
- Repository and Unit of Work patterns
- AutoMapper DTO mappings
- Cursor-independent pagination for product lists
- Swagger/OpenAPI documentation in development
- Serilog console and rolling-file logging with correlation IDs

## Requirements

- .NET 11 SDK
- SQL Server or SQL Server Express
- An AdventureWorks 2025 database
- Visual Studio 2026 or another compatible IDE (optional)

## Database configuration

The API reads the `DefaultConnection` connection string from configuration.

Example:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=AdventureWorks2025;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

For local development, it is recommended to keep machine-specific connection details out of source control:

```powershell
cd .\AdventureWorksAPI
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost\SQLEXPRESS;Database=AdventureWorks2025;Trusted_Connection=True;TrustServerCertificate=True;"
```

The default `appsettings.json` is configured for `monster\SQLEXPRESS`. Replace it or use a user secret as shown above.

## Run the API

Restore and start the project:

```powershell
dotnet restore
cd .\AdventureWorksAPI
dotnet run --launch-profile http
```

The HTTP profile starts at:

- API: `http://localhost:5181`
- Swagger UI: `http://localhost:5181/swagger` (development environment)
- OpenAPI JSON: `http://localhost:5181/openapi/v1.json`

The HTTPS profile is also available:

```powershell
dotnet run --launch-profile https
```

Its endpoints are available at `https://localhost:7036` and `http://localhost:5181`.

## API endpoints

Base route: `/api/product`

| Method | Route | Description | Success response |
|---|---|---|---|
| `GET` | `/api/product?pageNumber=1&pageSize=20` | Retrieves a paginated product list | `200 OK` |
| `GET` | `/api/product/{id}` | Retrieves a product by ID | `200 OK` or `404 Not Found` |
| `POST` | `/api/product` | Creates a product | `201 Created` |

Pagination constraints:

- `pageNumber` must be greater than `0`
- `pageSize` must be between `1` and `100`

### Create a product

```http
POST /api/product
Content-Type: application/json

{
  "name": "Example Mountain Bike",
  "productNumber": "MB-EXAMPLE-01",
  "makeFlag": true,
  "finishedGoodsFlag": true,
  "color": "Red",
  "safetyStockLevel": 100,
  "reorderPoint": 75,
  "standardCost": 500.00,
  "listPrice": 899.99,
  "size": null,
  "sizeUnitMeasureCode": null,
  "weightUnitMeasureCode": "LB",
  "weight": 25.5,
  "daysToManufacture": 3,
  "productLine": "M",
  "class": "H",
  "style": "U",
  "productSubcategoryId": null,
  "productModelId": null,
  "sellStartDate": "2026-01-01T00:00:00Z",
  "sellEndDate": null,
  "discontinuedDate": null
}
```

The API rejects duplicate product names or product numbers with `409 Conflict`.

## Logging

Serilog writes informational logs to:

- the console
- `Logs/app-log-YYYYMMDD.txt`

Logs include an HTTP correlation ID. The application creates log entries for each request and the log directory is created automatically.

## Project structure

```text
AdventureWorksAPI/
|-- Controllers/       Product API controllers
|-- DTOs/              Request and response models
|-- MappingProfiles/   AutoMapper configurations
|-- Models/            EF Core AdventureWorks entity models
|-- Repository/        Generic repository and Unit of Work abstractions
|-- Properties/        Visual Studio launch settings
|-- AppDbContext.cs    EF Core database context
|-- Program.cs         Application startup and dependency injection
`-- appsettings.json   Application and database configuration
```

## Build

```powershell
dotnet build .\AdventureWorksAPI.slnx
```

## License

Add your preferred license before distributing or publishing this project.
