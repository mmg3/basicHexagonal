# Basic Hexagonal Architecture API

ASP.NET Core starter targeting .NET 10 with API, Application, Domain, Infrastructure and xUnit projects. SQLite works out of the box. See the [starter guide](content/BasicHexagonal/README.md) for database providers, JWT, observability and architecture.

## Install for Visual Studio 2026

Install the **ASP.NET and web development** workload, .NET 10 targeting tools and runtime. For commands use the .NET 10 SDK or a compatible newer SDK.

Download an asset from [Releases](https://github.com/mmg3/basicHexagonal/releases) or extract the outer **basic-hexagonal** artifact from a successful [Actions run](https://github.com/mmg3/basicHexagonal/actions/workflows/validate-template.yml). GitHub's **Source code (zip)** contains the repository, not the Visual Studio installer.

### Option A — PowerShell and NuGet package

This creates the full solution with src, tests, shared build settings, central package versions, Docker files and README. From the download folder, adjust the version to match the asset.

~~~powershell
dotnet new install .\BasicHexagonal.Templates.1.0.0.nupkg
dotnet new list basic-hexagonal
dotnet new basic-hexagonal -n MyCompany.MyService
cd MyCompany.MyService
dotnet build
dotnet test
~~~

Open **MyCompany.MyService.sln** in Visual Studio. To remove the package use `dotnet new uninstall BasicHexagonal.Templates`.

For development you can install directly from a clone or extracted source archive with `dotnet new install .\content\BasicHexagonal` at the repository root. Keep the folder in place. Before switching sources run `dotnet new uninstall` and use the removal command listed for the existing template.

### Option B — Visual Studio ZIP

1. Close Visual Studio. Copy **BasicHexagonal.VisualStudio.zip** without extracting it into the user project templates directory. The usual path is `Documents\Visual Studio 18\Templates\ProjectTemplates`. Check **Tools → Options → User project templates location** if customized.
2. Reopen Visual Studio, select **Create a new project**, clear filters and search for **Basic Hexagonal Architecture API (VS)**.
3. Use a valid C# namespace such as **MyCompany.MyService** for the project name. Set **MyCompany.MyService.Api** as the startup project.
4. Build the solution and run all tests from Test Explorer.

Visual Studio creates five sibling projects. Each project includes its own build settings and dependency versions. Use option A if you need the shared props, Docker files and solution-level README.

Replace or remove the ZIP with the IDE closed to update or uninstall.

## Run locally

From the generated solution directory in PowerShell, choose the path for your layout.

~~~powershell
$env:ASPNETCORE_ENVIRONMENT = 'Development'
# Option A
dotnet run --project .\src\MyCompany.MyService.Api
# Option B
dotnet run --project .\MyCompany.MyService.Api
~~~

Open /swagger at the URL printed by the API. Replace sample credentials and the development signing key before deployment. Option A also supports `docker compose up --build`.

## Build and test the installers

Use Windows, PowerShell 7.2+, the .NET SDK and Visual Studio with the XML schemas installed. Run from the repository root.

~~~powershell
dotnet pack BasicHexagonal.TemplatePack.csproj -c Release -o artifacts
./scripts/New-VsTemplate.ps1
./scripts/Test-Packages.ps1 -Package ./artifacts/BasicHexagonal.Templates.1.0.0.nupkg
~~~

The tests install the package in a temporary CLI home, generate a solution and check the Dockerfile. They validate the ZIP manifests against the Visual Studio schema and simulate project name substitution. Both outputs are built and tested. Check discovery and creation manually in the IDE using option B.

## GitHub Actions and releases

Branch pushes, pull requests and manual runs build and test both installers on Windows. Download the **basic-hexagonal** artifact from the run. To publish, set Version in BasicHexagonal.TemplatePack.csproj, commit and push a matching tag such as **v1.0.0**. The workflow attaches both tested files to a GitHub Release. It does not publish to NuGet.org.
