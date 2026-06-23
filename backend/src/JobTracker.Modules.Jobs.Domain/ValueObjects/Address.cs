using JobTracker.Shared.Primitives;

namespace JobTracker.Modules.Jobs.Domain.ValueObjects;

public sealed class Address : ValueObject
{
    public string Street { get; }
    public string City { get; }
    public string State { get; }
    public string ZipCode { get; }
    public double? Latitude { get; }
    public double? Longitude { get; }

    private Address(string street, string city, string state, string zipCode, double? latitude, double? longitude)
    {
        Street = street;
        City = city;
        State = state;
        ZipCode = zipCode;
        Latitude = latitude;
        Longitude = longitude;
    }

    public static Address Create(
        string street,
        string city,
        string state,
        string zipCode,
        double? latitude = null,
        double? longitude = null) =>
        new(street, city, state, zipCode, latitude, longitude);

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Street;
        yield return City;
        yield return State;
        yield return ZipCode;
        yield return Latitude;
        yield return Longitude;
    }
}
