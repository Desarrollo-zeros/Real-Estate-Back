using FluentValidation;

namespace RealEstate.Application.Owners.Commands;

public class CreateOwnerCommandValidator : AbstractValidator<CreateOwnerCommand>
{
    public CreateOwnerCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(200).WithMessage("Name must not exceed 200 characters");

        RuleFor(x => x.Address)
            .NotEmpty().WithMessage("Address is required")
            .MaximumLength(500).WithMessage("Address must not exceed 500 characters");

        RuleFor(x => x.Birthday)
            .NotEmpty().WithMessage("Birthday is required")
            .LessThan(DateTime.UtcNow).WithMessage("Birthday must be in the past");
    }
}
