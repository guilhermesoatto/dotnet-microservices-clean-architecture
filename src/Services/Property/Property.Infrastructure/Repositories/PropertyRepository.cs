using Microsoft.EntityFrameworkCore;
using Property.Domain.Entities;
using Property.Domain.Repositories;
using Property.Infrastructure.Persistence;

namespace Property.Infrastructure.Repositories;

public class PropertyRepository : IPropertyRepository
{
    private readonly PropertyDbContext _context;

    public PropertyRepository(PropertyDbContext context)
    {
        _context = context;
    }

    public async Task<PropertyEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Properties.FindAsync(new object[] { id }, cancellationToken);
    }

    public async Task<IEnumerable<PropertyEntity>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Properties.ToListAsync(cancellationToken);
    }

    public async Task<PropertyEntity> AddAsync(PropertyEntity entity, CancellationToken cancellationToken = default)
    {
        await _context.Properties.AddAsync(entity, cancellationToken);
        return entity;
    }

    public Task UpdateAsync(PropertyEntity entity, CancellationToken cancellationToken = default)
    {
        _context.Properties.Update(entity);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(PropertyEntity entity, CancellationToken cancellationToken = default)
    {
        _context.Properties.Remove(entity);
        return Task.CompletedTask;
    }

    public async Task<IEnumerable<PropertyEntity>> GetByOwnerIdAsync(Guid ownerId, CancellationToken cancellationToken = default)
    {
        return await _context.Properties
            .Where(p => p.OwnerId == ownerId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<PropertyEntity>> GetByStatusAsync(PropertyStatus status, CancellationToken cancellationToken = default)
    {
        return await _context.Properties
            .Where(p => p.Status == status)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<PropertyEntity>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default)
    {
        return await _context.Properties
            .Where(p => p.Title.Contains(searchTerm) || p.Description.Contains(searchTerm))
            .ToListAsync(cancellationToken);
    }
}
