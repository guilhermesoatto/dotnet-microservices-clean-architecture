namespace Telemetry.Application.DTOs;

public record TelemetryEventDto(
    Guid Id,
    string EventType,
    string Source,
    string Data,
    Dictionary<string, string> Metadata,
    DateTime Timestamp,
    Guid? UserId,
    DateTime CreatedAt
);

public record CreateTelemetryEventDto(
    string EventType,
    string Source,
    string Data,
    Dictionary<string, string>? Metadata = null,
    Guid? UserId = null
);
