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
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Data Source=basic-hexagonal.db";

        services.AddDbContext<ExampleDbContext>(options =>
            options.UseSqlite(connectionString));

        services.AddScoped<IExampleRepository, EfExampleRepository>();
        return services;
    }
}