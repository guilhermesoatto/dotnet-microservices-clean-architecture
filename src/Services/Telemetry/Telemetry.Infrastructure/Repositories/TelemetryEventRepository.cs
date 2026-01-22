using Microsoft.EntityFrameworkCore;
using Telemetry.Domain.Entities;
using Telemetry.Domain.Repositories;
using Telemetry.Infrastructure.Persistence;

namespace Telemetry.Infrastructure.Repositories;

public class TelemetryEventRepository : ITelemetryEventRepository
{
    private readonly TelemetryDbContext _context;

    public TelemetryEventRepository(TelemetryDbContext context)
    {
        _context = context;
    }

    public async Task<TelemetryEvent?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.TelemetryEvents.FindAsync(new object[] { id }, cancellationToken);
    }

    public async Task<IEnumerable<TelemetryEvent>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.TelemetryEvents.ToListAsync(cancellationToken);
    }

    public async Task<TelemetryEvent> AddAsync(TelemetryEvent entity, CancellationToken cancellationToken = default)
    {
        await _context.TelemetryEvents.AddAsync(entity, cancellationToken);
        return entity;
    }

    public Task UpdateAsync(TelemetryEvent entity, CancellationToken cancellationToken = default)
    {
        _context.TelemetryEvents.Update(entity);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(TelemetryEvent entity, CancellationToken cancellationToken = default)
    {
        _context.TelemetryEvents.Remove(entity);
        return Task.CompletedTask;
    }

    public async Task<IEnumerable<TelemetryEvent>> GetByEventTypeAsync(string eventType, CancellationToken cancellationToken = default)
    {
        return await _context.TelemetryEvents
            .Where(e => e.EventType == eventType)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<TelemetryEvent>> GetBySourceAsync(string source, CancellationToken cancellationToken = default)
    {
        return await _context.TelemetryEvents
            .Where(e => e.Source == source)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<TelemetryEvent>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.TelemetryEvents
            .Where(e => e.UserId == userId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<TelemetryEvent>> GetByDateRangeAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default)
    {
        return await _context.TelemetryEvents
            .Where(e => e.Timestamp >= from && e.Timestamp <= to)
            .ToListAsync(cancellationToken);
    }
}
