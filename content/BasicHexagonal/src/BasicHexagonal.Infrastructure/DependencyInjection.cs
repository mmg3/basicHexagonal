using BasicHexagonal.Application.Examples;
using BasicHexagonal.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace BasicHexagonal.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Registers Infrastructure adapters. Replace the in-memory adapter with
    /// an implementation backed by your chosen persistence technology.
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IExampleRepository, InMemoryExampleRepository>();
        return services;
    }
}