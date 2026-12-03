# Basic Hexagonal Architecture

Reusable ASP.NET Core / .NET 10 starter using Ports and Adapters, with a practical cross-cutting stack.

## Solution structure

- **API**: HTTP controllers, composition root, JWT bearer validation, Swagger/OpenAPI, global exception handling, Serilog and OpenTelemetry.
- **Application**: use cases, ports, MediatR handlers and FluentValidation pipeline behavior.
- **Domain**: entities and business rules; no framework or infrastructure dependencies.
- **Infrastructure**: EF Core persistence adapters for SQLite, SQL Server and PostgreSQL.
- **Tests**: xUnit and Moq.

## Included technology

| Area | Technology |
|---|---|
| Runtime / API | .NET 10, ASP.NET Core |
| Request dispatch | MediatR 12.4.1 |
| Validation | FluentValidation 12 + MediatR pipeline behavior |
| Persistence | EF Core 10 + SQLite, SQL Server or PostgreSQL provider |
| Logging | Serilog + Console sink |
| Observability | OpenTelemetry traces and metrics, OTLP exporter |
| API documentation | Swagger / OpenAPI (Swashbuckle) |
| Authentication | JWT Bearer token validation |
| Unit testing | xUnit + Moq |
| Container | Dockerfile + Docker Compose |

Dapper and Testcontainers are intentionally not included. A database provider is an Infrastructure adapter: select one through configuration or add another EF Core provider there. Domain remains independent of EF Core and all other infrastructure packages.

## Run locally

Requirements: .NET 10 SDK.

~~~bash
dotnet restore
dotnet build
dotnet test
dotnet run --project src/BasicHexagonal.Api
~~~

The default provider is SQLite. In Development, Swagger UI is available at /swagger.

Sample endpoints:

- GET /api/examples
- POST /api/examples with JSON body: { "name": "First example" }

## Database provider selection

Choose the provider with Database:Provider and configure the matching connection string. Supported values are Sqlite, SqlServer and PostgreSql (also accepts Postgres).

| Provider | Configuration key | Example connection string |
|---|---|---|
| SQLite | ConnectionStrings:Sqlite | Data Source=basic-hexagonal.db |
| SQL Server | ConnectionStrings:SqlServer | Server=localhost;Database=BasicHexagonal;User Id=sa;Password=...;TrustServerCertificate=True |
| PostgreSQL | ConnectionStrings:PostgreSql | Host=localhost;Port=5432;Database=basic_hexagonal;Username=postgres;Password=... |

For example, to use SQL Server, update appsettings.json:

~~~json
{
  "Database": {
    "Provider": "SqlServer"
  },
  "ConnectionStrings": {
    "SqlServer": "Server=localhost;Database=BasicHexagonal;User Id=sa;Password=your-secret;TrustServerCertificate=True"
  }
}
~~~

You can override the same settings with environment variables:

~~~bash
Database__Provider=PostgreSql
ConnectionStrings__PostgreSql="Host=localhost;Port=5432;Database=basic_hexagonal;Username=postgres;Password=your-secret"
~~~

Do not commit real credentials. Use user secrets, environment variables or a secret manager. The application fails at startup if the provider is unsupported or its connection string is missing.

All three EF Core providers are included in the Infrastructure project so switching does not require code changes. To add another engine, add its EF Core provider package and a corresponding UseXxx branch in Infrastructure's AddInfrastructure method.

## Configuration

- **Database**: Database:Provider selects the engine; the matching ConnectionStrings entry supplies its connection string.
- **JWT**: configure Jwt:Issuer, Jwt:Audience and Jwt:SigningKey. Supply secrets through environment variables or a secret store, never commit production secrets.
- **OpenTelemetry**: traces and metrics are exported using OTLP. Configure the endpoint with OTEL_EXPORTER_OTLP_ENDPOINT.
- **Serilog**: request logging and console output are enabled. Extend sinks and enrichers as needed.

JWT Bearer validation is configured, but token issuance and user identity management are deliberately delegated to an Identity Provider (for example, Microsoft Entra ID or another OAuth2/OIDC provider). Add [Authorize] to endpoints that must require a valid token. The example endpoints remain anonymous to make the starter easy to run.

## Validation

Register validators in the Application assembly by implementing AbstractValidator<TRequest>. The MediatR pipeline behavior runs them before each handler and raises a FluentValidation ValidationException when a request is invalid. The global exception handler returns Problem Details responses.

## Persistence

The sample uses EF Core with EnsureCreated for a zero-setup demonstration. For production, replace EnsureCreated with EF Core migrations. **EF Core migrations are provider-specific**: maintain separate migration sets if the application must support multiple database engines. Keep DbContext and EF entities/configuration inside Infrastructure; do not reference EF Core from Domain or Application.

## Docker

Build and run:

~~~bash
docker compose up --build
~~~

The default is SQLite, persisted in a named Docker volume. To select SQL Server or PostgreSQL, set DATABASE_PROVIDER and the corresponding connection-string environment variable in your shell or an .env file. The database server must be reachable from the API container. Replace all example credentials and the development JWT signing key before deployment.

## Architecture rules

1. API depends on Application and Infrastructure.
2. Application owns use cases and ports.
3. Domain has no dependency on Application, Infrastructure, EF Core or ASP.NET Core.
4. Infrastructure implements Application ports.
5. Keep controllers thin; business rules belong in Domain and orchestration belongs in Application.

## Template parameters

The template replaces BasicHexagonal with the name supplied through -n / --name.
