using Analysis.Domain.Entities;
using Shared.Common.Application;

namespace Analysis.Domain.Repositories;

public interface IAnalysisResultRepository : IRepository<AnalysisResult>
{
    Task<IEnumerable<AnalysisResult>> GetByTelemetryEventIdAsync(Guid telemetryEventId, CancellationToken cancellationToken = default);
    Task<IEnumerable<AnalysisResult>> GetByStatusAsync(AnalysisStatus status, CancellationToken cancellationToken = default);
    Task<IEnumerable<AnalysisResult>> GetByEventTypeAsync(string eventType, CancellationToken cancellationToken = default);
}
