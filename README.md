# basicHexagonal

Reusable .NET 10 / ASP.NET Core solution template based on Hexagonal Architecture (Ports and Adapters).

The template provides a ready-to-run starter with EF Core + SQLite, FluentValidation, MediatR, Serilog, OpenTelemetry, Swagger/OpenAPI, JWT Bearer validation, xUnit, Moq and Docker.

Dapper and Testcontainers are intentionally excluded. Domain remains framework-independent; database, logging, telemetry and HTTP concerns are kept in the appropriate outer layers.

## Install for Visual Studio 2026

```powershell
git clone https://github.com/mmg3/basicHexagonal.git
cd basicHexagonal
dotnet new install .\content\BasicHexagonal
```

Then open Visual Studio 2026, choose **Create a new project**, and search for **Basic Hexagonal Architecture API**.

CLI:

```powershell
dotnet new basic-hexagonal -n MyCompany.MyService
```

## Run

From the generated solution directory:

```powershell
dotnet restore
dotnet build
dotnet test
dotnet run --project src/BasicHexagonal.Api
```

Swagger UI is available at `/swagger` in Development. The API uses SQLite by default and creates its demonstration database on startup.

## Docker

```powershell
docker compose up --build
```

See [the template README](content/BasicHexagonal/README.md) for architecture boundaries, configuration, JWT integration, validation, observability, persistence and production notes.

## Build a NuGet template package

```powershell
dotnet pack .\BasicHexagonal.TemplatePack.csproj -c Release
dotnet new install .\bin\Release\BasicHexagonal.Templates.1.0.0.nupkg
```

Publishing the package to NuGet.org or a private feed is a separate step; it has not been done.
