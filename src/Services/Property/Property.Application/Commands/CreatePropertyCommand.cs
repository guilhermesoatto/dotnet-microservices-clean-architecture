using MediatR;
using Property.Application.DTOs;
using Property.Domain.Entities;
using Shared.Common.Application;

namespace Property.Application.Commands;

public record CreatePropertyCommand(
    string Title,
    string Description,
    decimal Price,
    AddressDto Address,
    PropertyType Type,
    int Bedrooms,
    int Bathrooms,
    double Area,
    Guid OwnerId
) : IRequest<Result<PropertyDto>>;
