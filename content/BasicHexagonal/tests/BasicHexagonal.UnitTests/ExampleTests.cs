using BasicHexagonal.Domain.Entities;

namespace BasicHexagonal.UnitTests;

public sealed class ExampleTests
{
    [Fact]
    public void Create_trims_name_and_generates_identity()
    {
        var example = Example.Create("  Sample  ");

        Assert.Equal("Sample", example.Name);
        Assert.NotEqual(Guid.Empty, example.Id);
        Assert.True(example.CreatedAtUtc <= DateTime.UtcNow);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_rejects_empty_name(string name)
    {
        Assert.Throws<ArgumentException>(() => Example.Create(name));
    }
}