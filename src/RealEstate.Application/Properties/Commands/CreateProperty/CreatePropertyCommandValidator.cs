using FluentValidation;

namespace RealEstate.Application.Properties.Commands.CreateProperty;

public class CreatePropertyCommandValidator : AbstractValidator<CreatePropertyCommand>
{
    public CreatePropertyCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(200).WithMessage("Name must not exceed 200 characters");

        RuleFor(x => x.Address)
            .NotEmpty().WithMessage("Address is required")
            .MaximumLength(500).WithMessage("Address must not exceed 500 characters");

        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0).WithMessage("Price must be non-negative");

        RuleFor(x => x.CodeInternal)
            .NotEmpty().WithMessage("Internal code is required")
            .MaximumLength(50).WithMessage("Internal code must not exceed 50 characters");

        RuleFor(x => x.Year)
            .InclusiveBetween(1800, DateTime.UtcNow.Year + 5)
            .WithMessage($"Year must be between 1800 and {DateTime.UtcNow.Year + 5}");

        RuleFor(x => x.IdOwner)
            .NotEmpty().WithMessage("Owner ID is required");
    }
}
