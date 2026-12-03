# basicHexagonal

Reusable .NET 10 / ASP.NET Core starter based on the basic Hexagonal Architecture (Ports and Adapters) used in [mmg3/TodayPhrase](https://github.com/mmg3/TodayPhrase).

This repository contains a **.NET solution template**, not a copy of the TodayPhrase application. SQL Server, MongoDB, Debezium, Kafka, Docker and phrase-specific business code are intentionally excluded.

## Install for Visual Studio 2026

Visual Studio 2026 uses the .NET template engine. Install the template from a local clone of this repository:

```powershell
git clone https://github.com/mmg3/basicHexagonal.git
cd basicHexagonal
dotnet new install .\content\BasicHexagonal
```

Then open Visual Studio 2026, choose **Create a new project**, and search for **Basic Hexagonal Architecture API**.

You can also create a solution from the terminal:

```powershell
dotnet new basic-hexagonal -n MyCompany.MyService
```

To uninstall the local template:

```powershell
dotnet new uninstall .\content\BasicHexagonal
```

## Build a NuGet template package

From the repository root:

```powershell
dotnet pack .\BasicHexagonal.TemplatePack.csproj -c Release
dotnet new install .\bin\Release\BasicHexagonal.Templates.1.0.0.nupkg
```

After publishing the package to NuGet.org or a private NuGet feed, it can be installed with:

```powershell
dotnet new install BasicHexagonal.Templates
```

## What's included

- API / Presentation: ASP.NET Core controllers and composition root.
- Application: use cases, DTOs, ports and MediatR handlers.
- Domain: entities and business rules.
- Infrastructure: adapter implementation and dependency registration.
- Unit tests: a small domain test project.

The included in-memory repository makes the generated solution runnable immediately. Replace it with a durable adapter for real applications.

## Validation

The generated solution should be checked with `dotnet restore`, `dotnet build` and `dotnet test` using the .NET 10 SDK. The repository CI validates the generated template on pushes and pull requests.

## References

- [.NET templates for authors](https://learn.microsoft.com/dotnet/core/tools/templates)
- [Create a project template](https://learn.microsoft.com/dotnet/core/tutorials/cli-templates-create-project-template)
- [Visual Studio template integration](https://learn.microsoft.com/dotnet/core/tools/templates#visual-studio-integration)