using FluentValidation;
using Property.Application.Commands;

namespace Property.Application.Validators;

public class CreatePropertyCommandValidator : AbstractValidator<CreatePropertyCommand>
{
    public CreatePropertyCommandValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Description)
            .NotEmpty()
            .MaximumLength(2000);

        RuleFor(x => x.Price)
            .GreaterThan(0);

        RuleFor(x => x.Bedrooms)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.Bathrooms)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.Area)
            .GreaterThan(0);

        RuleFor(x => x.Address)
            .NotNull();

        When(x => x.Address != null, () =>
        {
            RuleFor(x => x.Address.Street).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Address.City).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Address.State).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Address.ZipCode).NotEmpty().MaximumLength(20);
            RuleFor(x => x.Address.Country).NotEmpty().MaximumLength(100);
        });
    }
}
