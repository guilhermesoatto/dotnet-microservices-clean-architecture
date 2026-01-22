using FluentValidation;
using Telemetry.Application.Commands;

namespace Telemetry.Application.Validators;

public class CreateTelemetryEventCommandValidator : AbstractValidator<CreateTelemetryEventCommand>
{
    public CreateTelemetryEventCommandValidator()
    {
        RuleFor(x => x.EventType)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Source)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Data)
            .NotEmpty();
    }
}
