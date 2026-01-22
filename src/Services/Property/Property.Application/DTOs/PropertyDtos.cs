using Property.Domain.Entities;

namespace Property.Application.DTOs;

public record PropertyDto(
    Guid Id,
    string Title,
    string Description,
    decimal Price,
    AddressDto Address,
    string Type,
    string Status,
    int Bedrooms,
    int Bathrooms,
    double Area,
    Guid OwnerId,
    DateTime CreatedAt
);

public record AddressDto(
    string Street,
    string City,
    string State,
    string ZipCode,
    string Country
);

public record CreatePropertyDto(
    string Title,
    string Description,
    decimal Price,
    AddressDto Address,
    PropertyType Type,
    int Bedrooms,
    int Bathrooms,
    double Area,
    Guid OwnerId
);

public record UpdatePropertyDto(
    string Title,
    string Description,
    decimal Price
);
