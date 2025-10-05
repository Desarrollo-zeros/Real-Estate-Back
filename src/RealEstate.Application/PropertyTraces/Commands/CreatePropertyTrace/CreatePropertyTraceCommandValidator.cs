using FluentValidation;

namespace RealEstate.Application.PropertyTraces.Commands.CreatePropertyTrace;

public class CreatePropertyTraceCommandValidator : AbstractValidator<CreatePropertyTraceCommand>
{
    public CreatePropertyTraceCommandValidator()
    {
        RuleFor(x => x.IdProperty)
            .NotEmpty().WithMessage("Property ID is required");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(200).WithMessage("Name must not exceed 200 characters");

        RuleFor(x => x.DateSale)
            .NotEmpty().WithMessage("Date of sale is required");

        RuleFor(x => x.Value)
            .GreaterThanOrEqualTo(0).WithMessage("Value cannot be negative");

        RuleFor(x => x.Tax)
            .GreaterThanOrEqualTo(0).WithMessage("Tax cannot be negative");
    }
}
