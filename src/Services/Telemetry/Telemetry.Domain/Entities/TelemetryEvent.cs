using Shared.Common.Domain;

namespace Telemetry.Domain.Entities;

public class TelemetryEvent : AggregateRoot
{
    public string EventType { get; private set; }
    public string Source { get; private set; }
    public string Data { get; private set; }
    public Dictionary<string, string> Metadata { get; private set; }
    public DateTime Timestamp { get; private set; }
    public Guid? UserId { get; private set; }

    private TelemetryEvent() : base() { }

    public TelemetryEvent(
        string eventType,
        string source,
        string data,
        Dictionary<string, string>? metadata = null,
        Guid? userId = null)
        : base()
    {
        EventType = eventType;
        Source = source;
        Data = data;
        Metadata = metadata ?? new Dictionary<string, string>();
        Timestamp = DateTime.UtcNow;
        UserId = userId;
    }

    public void AddMetadata(string key, string value)
    {
        Metadata[key] = value;
        MarkAsUpdated();
    }
}
