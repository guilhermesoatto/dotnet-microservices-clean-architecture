using Microsoft.EntityFrameworkCore;
using Analysis.Domain.Entities;
using Analysis.Domain.Repositories;
using Analysis.Infrastructure.Persistence;

namespace Analysis.Infrastructure.Repositories;

public class AnalysisResultRepository : IAnalysisResultRepository
{
    private readonly AnalysisDbContext _context;

    public AnalysisResultRepository(AnalysisDbContext context)
    {
        _context = context;
    }

    public async Task<AnalysisResult?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.AnalysisResults.FindAsync(new object[] { id }, cancellationToken);
    }

    public async Task<IEnumerable<AnalysisResult>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.AnalysisResults.ToListAsync(cancellationToken);
    }

    public async Task<AnalysisResult> AddAsync(AnalysisResult entity, CancellationToken cancellationToken = default)
    {
        await _context.AnalysisResults.AddAsync(entity, cancellationToken);
        return entity;
    }

    public Task UpdateAsync(AnalysisResult entity, CancellationToken cancellationToken = default)
    {
        _context.AnalysisResults.Update(entity);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(AnalysisResult entity, CancellationToken cancellationToken = default)
    {
        _context.AnalysisResults.Remove(entity);
        return Task.CompletedTask;
    }

    public async Task<IEnumerable<AnalysisResult>> GetByTelemetryEventIdAsync(Guid telemetryEventId, CancellationToken cancellationToken = default)
    {
        return await _context.AnalysisResults
            .Where(a => a.TelemetryEventId == telemetryEventId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<AnalysisResult>> GetByStatusAsync(AnalysisStatus status, CancellationToken cancellationToken = default)
    {
        return await _context.AnalysisResults
            .Where(a => a.Status == status)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<AnalysisResult>> GetByEventTypeAsync(string eventType, CancellationToken cancellationToken = default)
    {
        return await _context.AnalysisResults
            .Where(a => a.EventType == eventType)
            .ToListAsync(cancellationToken);
    }
}
