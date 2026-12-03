using FluentValidation;

namespace BasicHexagonal.Application.Examples;

public sealed class CreateExampleValidator : AbstractValidator<CreateExample>
{
    public CreateExampleValidator()
    {
        RuleFor(request => request.Name)
            .NotEmpty()
            .MaximumLength(200);
    }
}