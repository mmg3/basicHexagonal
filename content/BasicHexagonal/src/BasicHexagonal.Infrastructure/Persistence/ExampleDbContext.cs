using BasicHexagonal.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BasicHexagonal.Infrastructure.Persistence;

public sealed class ExampleDbContext(DbContextOptions<ExampleDbContext> options) : DbContext(options)
{
    public DbSet<Example> Examples => Set<Example>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Example>(entity =>
        {
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Name).HasMaxLength(200).IsRequired();
            entity.Property(item => item.CreatedAtUtc).IsRequired();
        });
    }
}