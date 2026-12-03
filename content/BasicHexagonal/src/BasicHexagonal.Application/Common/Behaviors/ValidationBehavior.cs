using FluentValidation;
using MediatR;

namespace BasicHexagonal.Application.Common.Behaviors;

/// <summary>Runs all FluentValidation validators before the request handler.</summary>
public sealed class ValidationBehavior<TRequest, TResponse>(
    IEnumerable<IValidator<TRequest>> validators) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var validationTasks = validators.Select(validator =>
            validator.ValidateAsync(request, cancellationToken));
        var results = await Task.WhenAll(validationTasks);
        var failures = results.SelectMany(result => result.Errors)
            .Where(failure => failure is not null)
            .ToArray();

        if (failures.Length > 0)
            throw new ValidationException(failures);

        return await next();
    }
}