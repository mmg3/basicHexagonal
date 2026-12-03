using BasicHexagonal.Application.Examples;
using BasicHexagonal.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BasicHexagonal.Infrastructure.Persistence;

/// <summary>EF Core adapter for the Application repository port.</summary>
public sealed class EfExampleRepository(ExampleDbContext dbContext) : IExampleRepository
{
    public async Task AddAsync(Example example, CancellationToken cancellationToken)
    {
        await dbContext.Examples.AddAsync(example, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Example>> ListAsync(CancellationToken cancellationToken) =>
        await dbContext.Examples
            .AsNoTracking()
            .OrderByDescending(item => item.CreatedAtUtc)
            .ToListAsync(cancellationToken);
}