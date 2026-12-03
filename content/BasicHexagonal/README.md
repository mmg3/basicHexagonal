# Basic Hexagonal Architecture

Reusable ASP.NET Core / .NET 10 starter using Ports and Adapters, with a practical cross-cutting stack.

## Solution structure

- **API**: HTTP controllers, composition root, JWT bearer validation, Swagger/OpenAPI, global exception handling, Serilog and OpenTelemetry.
- **Application**: use cases, ports, MediatR handlers and FluentValidation pipeline behavior.
- **Domain**: entities and business rules; no framework or infrastructure dependencies.
- **Infrastructure**: EF Core SQLite adapter and persistence registration.
- **Tests**: xUnit and Moq.

## Included technology

| Area | Technology |
|---|---|
| Runtime / API | .NET 10, ASP.NET Core |
| Request dispatch | MediatR 12.4.1 |
| Validation | FluentValidation 12 + MediatR pipeline behavior |
| Persistence | EF Core 10 + SQLite |
| Logging | Serilog + Console sink |
| Observability | OpenTelemetry traces and metrics, OTLP exporter |
| API documentation | Swagger / OpenAPI (Swashbuckle) |
| Authentication | JWT Bearer token validation |
| Unit testing | xUnit + Moq |
| Container | Dockerfile + Docker Compose |

Dapper and Testcontainers are intentionally not included. A database provider is an Infrastructure adapter: replace SQLite with another EF Core provider when required. The template keeps Domain independent of EF Core and all other infrastructure packages.

## Run locally

Requirements: .NET 10 SDK.

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project src/BasicHexagonal.Api
```

The API creates the SQLite database on startup. In Development, Swagger UI is available at `/swagger`.

Sample endpoints:

- `GET /api/examples`
- `POST /api/examples` with JSON body: `{ "name": "First example" }`

## Configuration

- **Database**: `ConnectionStrings:DefaultConnection` in appsettings.json. The default is a local SQLite file.
- **JWT**: configure `Jwt:Issuer`, `Jwt:Audience` and `Jwt:SigningKey`. Supply secrets through environment variables or a secret store, never commit production secrets.
- **OpenTelemetry**: traces and metrics are exported using OTLP (default collector endpoint `http://localhost:4317`). Configure the endpoint with `OTEL_EXPORTER_OTLP_ENDPOINT`.
- **Serilog**: request logging and console output are enabled. Extend sinks and enrichers as needed.

JWT Bearer validation is configured, but token issuance and user identity management are deliberately delegated to an Identity Provider (for example, Microsoft Entra ID or another OAuth2/OIDC provider). Add `[Authorize]` to endpoints that must require a valid token. The example endpoints remain anonymous to make the starter easy to run.

## Validation

Register validators in the Application assembly by implementing `AbstractValidator<TRequest>`. The MediatR pipeline behavior runs them before each handler and raises a FluentValidation `ValidationException` when a request is invalid. The global exception handler returns Problem Details responses.

## Persistence

The sample uses EF Core with SQLite and `EnsureCreated` for a zero-setup demonstration. For production, replace `EnsureCreated` with EF Core migrations and use a managed database/provider appropriate to your deployment. Keep DbContext and EF entities/configuration inside Infrastructure; do not reference EF Core from Domain or Application.

## Docker

Build and run:

```bash
docker compose up --build
```

The API listens on port 8080 and persists its SQLite file in a named Docker volume. Replace the development JWT signing key in compose with a secure secret before deployment.

## Architecture rules

1. API depends on Application and Infrastructure.
2. Application owns use cases and ports.
3. Domain has no dependency on Application, Infrastructure, EF Core or ASP.NET Core.
4. Infrastructure implements Application ports.
5. Keep controllers thin; business rules belong in Domain and orchestration belongs in Application.

## Template parameters

The template replaces `BasicHexagonal` with the name supplied through `-n` / `--name`.
