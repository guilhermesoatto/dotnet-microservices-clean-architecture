using MediatR;
using Property.Application.DTOs;
using Property.Application.Queries;
using Property.Domain.Repositories;
using Shared.Common.Application;

namespace Property.Application.Handlers;

public class GetPropertyByIdQueryHandler : IRequestHandler<GetPropertyByIdQuery, Result<PropertyDto>>
{
    private readonly IPropertyRepository _propertyRepository;

    public GetPropertyByIdQueryHandler(IPropertyRepository propertyRepository)
    {
        _propertyRepository = propertyRepository;
    }

    public async Task<Result<PropertyDto>> Handle(GetPropertyByIdQuery request, CancellationToken cancellationToken)
    {
        var property = await _propertyRepository.GetByIdAsync(request.Id, cancellationToken);
        
        if (property == null)
            return Result.Failure<PropertyDto>("Property not found");

        var dto = new PropertyDto(
            property.Id,
            property.Title,
            property.Description,
            property.Price,
            new AddressDto(
                property.Address.Street,
                property.Address.City,
                property.Address.State,
                property.Address.ZipCode,
                property.Address.Country
            ),
            property.Type.ToString(),
            property.Status.ToString(),
            property.Bedrooms,
            property.Bathrooms,
            property.Area,
            property.OwnerId,
            property.CreatedAt
        );

        return Result.Success(dto);
    }
}

public class GetAllPropertiesQueryHandler : IRequestHandler<GetAllPropertiesQuery, Result<IEnumerable<PropertyDto>>>
{
    private readonly IPropertyRepository _propertyRepository;

    public GetAllPropertiesQueryHandler(IPropertyRepository propertyRepository)
    {
        _propertyRepository = propertyRepository;
    }

    public async Task<Result<IEnumerable<PropertyDto>>> Handle(GetAllPropertiesQuery request, CancellationToken cancellationToken)
    {
        var properties = await _propertyRepository.GetAllAsync(cancellationToken);

        var dtos = properties.Select(property => new PropertyDto(
            property.Id,
            property.Title,
            property.Description,
            property.Price,
            new AddressDto(
                property.Address.Street,
                property.Address.City,
                property.Address.State,
                property.Address.ZipCode,
                property.Address.Country
            ),
            property.Type.ToString(),
            property.Status.ToString(),
            property.Bedrooms,
            property.Bathrooms,
            property.Area,
            property.OwnerId,
            property.CreatedAt
        ));

        return Result.Success(dtos);
    }
}
