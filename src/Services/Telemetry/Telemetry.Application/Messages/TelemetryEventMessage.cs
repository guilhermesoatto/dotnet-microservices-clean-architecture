namespace Telemetry.Application.Messages;

public record TelemetryEventMessage
{
    public Guid Id { get; init; }
    public string EventType { get; init; } = string.Empty;
    public string Source { get; init; } = string.Empty;
    public string Data { get; init; } = string.Empty;
    public Dictionary<string, string> Metadata { get; init; } = new();
    public DateTime Timestamp { get; init; }
    public Guid? UserId { get; init; }
}
