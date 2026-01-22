namespace Analysis.Application.Services;

public interface IAnalysisService
{
    Task<(string Result, Dictionary<string, string> Metrics)> AnalyzeAsync(
        string eventType,
        string data,
        Dictionary<string, string> metadata,
        CancellationToken cancellationToken = default);
}
