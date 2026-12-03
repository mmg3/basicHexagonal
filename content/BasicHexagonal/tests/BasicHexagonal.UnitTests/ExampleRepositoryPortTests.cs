using BasicHexagonal.Application.Examples;
using BasicHexagonal.Domain.Entities;
using Moq;
using Xunit;

namespace BasicHexagonal.UnitTests;

public sealed class ExampleRepositoryPortTests
{
    [Fact]
    public async Task AddAsync_CallsRepositoryAdapterPort()
    {
        var repository = new Mock<IExampleRepository>();
        var example = Example.Create("Hexagonal example");

        await repository.Object.AddAsync(example, CancellationToken.None);

        repository.Verify(
            item => item.AddAsync(example, It.IsAny<CancellationToken>()),
            Times.Once);
    }
}