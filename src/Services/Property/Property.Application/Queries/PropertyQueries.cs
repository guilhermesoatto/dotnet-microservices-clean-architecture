using MediatR;
using Property.Application.DTOs;
using Shared.Common.Application;

namespace Property.Application.Queries;

public record GetPropertyByIdQuery(Guid Id) : IRequest<Result<PropertyDto>>;

public record GetAllPropertiesQuery() : IRequest<Result<IEnumerable<PropertyDto>>>;

public record GetPropertiesByOwnerQuery(Guid OwnerId) : IRequest<Result<IEnumerable<PropertyDto>>>;
