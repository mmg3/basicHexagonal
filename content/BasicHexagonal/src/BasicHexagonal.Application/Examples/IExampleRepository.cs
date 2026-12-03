using BasicHexagonal.Domain.Entities;

namespace BasicHexagonal.Application.Examples;

/// <summary>
/// Output port: Application defines the contract; Infrastructure supplies an adapter.
/// </summary>
public interface IExampleRepository
{
    Task AddAsync(Example example, CancellationToken cancellationToken);
    Task<IReadOnlyList<Example>> ListAsync(CancellationToken cancellationToken);
}