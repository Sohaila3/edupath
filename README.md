# EduPath Web API

A minimal ASP.NET Core Web API scaffold for the EduPath project targeting .NET 9.

Getting started

1. Install .NET 9 SDK (if not already installed).
2. From the project root run:

```bash
dotnet restore
dotnet build
dotnet run
```

The API will run and Swagger UI will be available at `https://localhost:5001/swagger` (development environment).

Database

The default connection string uses LocalDB for development. Update `appsettings.json` to point to your SQL Server instance.

Migrations

To add migrations (once `dotnet-ef` is available), run:

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```


