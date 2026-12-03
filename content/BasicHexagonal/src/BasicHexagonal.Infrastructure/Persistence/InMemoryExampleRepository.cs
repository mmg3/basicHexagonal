using System.Collections.Concurrent;
using BasicHexagonal.Application.Examples;
using BasicHexagonal.Domain.Entities;

namespace BasicHexagonal.Infrastructure.Persistence;

/// <summary>
/// Demonstration adapter. It keeps data in memory and loses it when the API stops.
/// </summary>
public sealed class InMemoryExampleRepository : IExampleRepository
{
    private readonly ConcurrentDictionary<Guid, Example> _items = new();

    public Task AddAsync(Example example, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _items[example.Id] = example;
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<Example>> ListAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        IReadOnlyList<Example> result = _items.Values
            .OrderByDescending(item => item.CreatedAtUtc)
            .ToArray();

        return Task.FromResult(result);
    }
}