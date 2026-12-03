namespace BasicHexagonal.Domain.Entities;

/// <summary>
/// Example aggregate used to demonstrate where domain state and business rules belong.
/// Replace it with concepts from your own business domain.
/// </summary>
public sealed class Example
{
    private Example() { }

    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public DateTime CreatedAtUtc { get; private set; }

    public static Example Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.", nameof(name));

        return new Example
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };
    }
}