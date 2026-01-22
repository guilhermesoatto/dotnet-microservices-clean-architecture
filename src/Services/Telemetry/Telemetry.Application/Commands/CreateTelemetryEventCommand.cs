using MediatR;
using Telemetry.Application.DTOs;
using Shared.Common.Application;

namespace Telemetry.Application.Commands;

public record CreateTelemetryEventCommand(
    string EventType,
    string Source,
    string Data,
    Dictionary<string, string>? Metadata = null,
    Guid? UserId = null
) : IRequest<Result<TelemetryEventDto>>;
