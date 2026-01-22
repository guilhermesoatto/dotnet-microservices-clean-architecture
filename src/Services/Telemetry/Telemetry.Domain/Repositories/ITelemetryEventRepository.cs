using Telemetry.Domain.Entities;
using Shared.Common.Application;

namespace Telemetry.Domain.Repositories;

public interface ITelemetryEventRepository : IRepository<TelemetryEvent>
{
    Task<IEnumerable<TelemetryEvent>> GetByEventTypeAsync(string eventType, CancellationToken cancellationToken = default);
    Task<IEnumerable<TelemetryEvent>> GetBySourceAsync(string source, CancellationToken cancellationToken = default);
    Task<IEnumerable<TelemetryEvent>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<TelemetryEvent>> GetByDateRangeAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default);
}
