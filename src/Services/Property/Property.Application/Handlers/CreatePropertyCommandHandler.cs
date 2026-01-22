using MediatR;
using Property.Application.Commands;
using Property.Application.DTOs;
using Property.Domain.Entities;
using Property.Domain.Repositories;
using Property.Domain.ValueObjects;
using Shared.Common.Application;

namespace Property.Application.Handlers;

public class CreatePropertyCommandHandler : IRequestHandler<CreatePropertyCommand, Result<PropertyDto>>
{
    private readonly IPropertyRepository _propertyRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreatePropertyCommandHandler(
        IPropertyRepository propertyRepository,
        IUnitOfWork unitOfWork)
    {
        _propertyRepository = propertyRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<PropertyDto>> Handle(CreatePropertyCommand request, CancellationToken cancellationToken)
    {
        var address = new Address(
            request.Address.Street,
            request.Address.City,
            request.Address.State,
            request.Address.ZipCode,
            request.Address.Country
        );

        var property = new PropertyEntity(
            request.Title,
            request.Description,
            request.Price,
            address,
            request.Type,
            request.Bedrooms,
            request.Bathrooms,
            request.Area,
            request.OwnerId
        );

        await _propertyRepository.AddAsync(property, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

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
