using Shared.Common.Domain;

namespace Analysis.Domain.Entities;

public class AnalysisResult : AggregateRoot
{
    public Guid TelemetryEventId { get; private set; }
    public string EventType { get; private set; }
    public string AnalysisType { get; private set; }
    public string Result { get; private set; }
    public Dictionary<string, string> Metrics { get; private set; }
    public AnalysisStatus Status { get; private set; }
    public DateTime ProcessedAt { get; private set; }
    public string? ErrorMessage { get; private set; }

    private AnalysisResult() : base() { }

    public AnalysisResult(
        Guid telemetryEventId,
        string eventType,
        string analysisType)
        : base()
    {
        TelemetryEventId = telemetryEventId;
        EventType = eventType;
        AnalysisType = analysisType;
        Result = string.Empty;
        Metrics = new Dictionary<string, string>();
        Status = AnalysisStatus.Pending;
        ProcessedAt = DateTime.UtcNow;
    }

    public void MarkAsProcessing()
    {
        Status = AnalysisStatus.Processing;
        MarkAsUpdated();
    }

    public void Complete(string result, Dictionary<string, string> metrics)
    {
        Status = AnalysisStatus.Completed;
        Result = result;
        Metrics = metrics;
        ProcessedAt = DateTime.UtcNow;
        MarkAsUpdated();
    }

    public void Fail(string errorMessage)
    {
        Status = AnalysisStatus.Failed;
        ErrorMessage = errorMessage;
        ProcessedAt = DateTime.UtcNow;
        MarkAsUpdated();
    }
}

public enum AnalysisStatus
{
    Pending = 1,
    Processing = 2,
    Completed = 3,
    Failed = 4
}
