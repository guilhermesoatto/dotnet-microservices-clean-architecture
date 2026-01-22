using Property.Domain.Entities;
using Shared.Common.Application;

namespace Property.Domain.Repositories;

public interface IPropertyRepository : IRepository<PropertyEntity>
{
    Task<IEnumerable<PropertyEntity>> GetByOwnerIdAsync(Guid ownerId, CancellationToken cancellationToken = default);
    Task<IEnumerable<PropertyEntity>> GetByStatusAsync(PropertyStatus status, CancellationToken cancellationToken = default);
    Task<IEnumerable<PropertyEntity>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default);
}
