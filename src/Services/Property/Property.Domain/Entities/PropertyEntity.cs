using Shared.Common.Domain;
using Property.Domain.ValueObjects;

namespace Property.Domain.Entities;

public class PropertyEntity : AggregateRoot
{
    public string Title { get; private set; }
    public string Description { get; private set; }
    public decimal Price { get; private set; }
    public Address Address { get; private set; }
    public PropertyType Type { get; private set; }
    public PropertyStatus Status { get; private set; }
    public int Bedrooms { get; private set; }
    public int Bathrooms { get; private set; }
    public double Area { get; private set; }
    public Guid OwnerId { get; private set; }

    private PropertyEntity() : base() { }

    public PropertyEntity(
        string title,
        string description,
        decimal price,
        Address address,
        PropertyType type,
        int bedrooms,
        int bathrooms,
        double area,
        Guid ownerId)
        : base()
    {
        Title = title;
        Description = description;
        Price = price;
        Address = address;
        Type = type;
        Status = PropertyStatus.Available;
        Bedrooms = bedrooms;
        Bathrooms = bathrooms;
        Area = area;
        OwnerId = ownerId;
    }

    public void UpdateDetails(string title, string description, decimal price)
    {
        Title = title;
        Description = description;
        Price = price;
        MarkAsUpdated();
    }

    public void UpdateAddress(Address address)
    {
        Address = address;
        MarkAsUpdated();
    }

    public void ChangeStatus(PropertyStatus status)
    {
        Status = status;
        MarkAsUpdated();
    }

    public void Sell()
    {
        Status = PropertyStatus.Sold;
        MarkAsUpdated();
    }

    public void Rent()
    {
        Status = PropertyStatus.Rented;
        MarkAsUpdated();
    }

    public void MakeAvailable()
    {
        Status = PropertyStatus.Available;
        MarkAsUpdated();
    }
}

public enum PropertyType
{
    House = 1,
    Apartment = 2,
    Condo = 3,
    Land = 4,
    Commercial = 5
}

public enum PropertyStatus
{
    Available = 1,
    Rented = 2,
    Sold = 3,
    UnderContract = 4
}
