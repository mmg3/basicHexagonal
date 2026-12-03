using BasicHexagonal.Domain.Entities;
using MediatR;

namespace BasicHexagonal.Application.Examples;

public sealed record CreateExample(string Name) : IRequest<ExampleDto>;
public sealed record ListExamples : IRequest<IReadOnlyList<ExampleDto>>;

public sealed class CreateExampleHandler(IExampleRepository repository)
    : IRequestHandler<CreateExample, ExampleDto>
{
    public async Task<ExampleDto> Handle(CreateExample request, CancellationToken cancellationToken)
    {
        var example = Example.Create(request.Name);
        await repository.AddAsync(example, cancellationToken);

        return new ExampleDto(example.Id, example.Name, example.CreatedAtUtc);
    }
}

public sealed class ListExamplesHandler(IExampleRepository repository)
    : IRequestHandler<ListExamples, IReadOnlyList<ExampleDto>>
{
    public async Task<IReadOnlyList<ExampleDto>> Handle(
        ListExamples request,
        CancellationToken cancellationToken)
    {
        var examples = await repository.ListAsync(cancellationToken);

        return examples
            .Select(example => new ExampleDto(example.Id, example.Name, example.CreatedAtUtc))
            .ToArray();
    }
}