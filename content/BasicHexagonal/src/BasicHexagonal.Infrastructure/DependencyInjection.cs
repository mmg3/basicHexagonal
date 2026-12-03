using BasicHexagonal.Application.Examples;
using BasicHexagonal.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BasicHexagonal.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var provider = configuration["Database:Provider"] ?? "Sqlite";
        var connectionString = configuration.GetConnectionString(provider)
            ?? throw new InvalidOperationException(
                $"Connection string 'ConnectionStrings:{provider}' is not configured.");

        services.AddDbContext<ExampleDbContext>(options =>
        {
            switch (provider.Trim().ToLowerInvariant())
            {
                case "sqlite":
                    options.UseSqlite(connectionString);
                    break;
                case "sqlserver":
                    options.UseSqlServer(connectionString);
                    break;
                case "postgresql":
                case "postgres":
                    options.UseNpgsql(connectionString);
                    break;
                default:
                    throw new InvalidOperationException(
                        $"Unsupported database provider '{provider}'. Supported providers: Sqlite, SqlServer, PostgreSql.");
            }
        });

        services.AddScoped<IExampleRepository, EfExampleRepository>();
        return services;
    }
}