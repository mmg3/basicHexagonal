# Basic Hexagonal Architecture

A starter solution for ASP.NET Core on .NET 10, extracted from the architectural patterns used in [TodayPhrase](https://github.com/mmg3/TodayPhrase) and simplified into a reusable Ports and Adapters template.

## Solution structure

```text
src/
  BasicHexagonal.Api/             # Driving adapter: HTTP endpoints and composition root
  BasicHexagonal.Application/     # Use cases, DTOs, input/output ports
  BasicHexagonal.Domain/          # Entities and business rules
  BasicHexagonal.Infrastructure/  # Driven adapters and dependency injection
tests/
  BasicHexagonal.UnitTests/
```

## Dependency rule

- **API** calls Application use cases and configures the application.
- **Application** owns the use cases and defines ports (for example, `IExampleRepository`).
- **Domain** contains business concepts and does not depend on other projects.
- **Infrastructure** implements Application ports and may depend on Application and Domain.
- Infrastructure is replaceable: the included in-memory repository is only a working example, not production persistence.

The sample uses MediatR to dispatch application requests. It deliberately does not include SQL Server, MongoDB, Debezium, Kafka, Docker, or other TodayPhrase-specific infrastructure.

## Run

Requirements: .NET 10 SDK.

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project src/BasicHexagonal.Api
```

The sample endpoints are:

- `GET /api/examples`
- `POST /api/examples` with JSON body: `{ "name": "First example" }`

Data is held in memory and is reset when the API process stops.

## Customize

1. Rename or replace the `Example` domain entity with a real business concept.
2. Add use cases and ports in Application.
3. Implement the ports in Infrastructure (EF Core, Dapper, MongoDB, an external API, etc.).
4. Register the adapters in `DependencyInjection.AddInfrastructure`.
5. Keep controllers thin: HTTP concerns belong in API; business rules belong in Domain; orchestration belongs in Application.

## Template parameters

The template replaces `BasicHexagonal` with the name supplied through `-n` / `--name`.

## License

Use and adapt this starter for your own projects. See the repository license for distribution terms.