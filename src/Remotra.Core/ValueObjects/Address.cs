namespace Remotra.Core.ValueObjects;

public sealed class Address : IEquatable<Address>
{
    public string Street { get; private set; } = string.Empty;
    public string City { get; private set; } = string.Empty;
    public string Province { get; private set; } = string.Empty;
    public string PostalCode { get; private set; } = string.Empty;
    public string Country { get; private set; } = string.Empty;

    private Address() { }

    private Address(string street, string city, string province, string postalCode, string country)
    {
        Street = street;
        City = city;
        Province = province;
        PostalCode = postalCode;
        Country = country;
    }

    public static Address Create(string street, string city, string province, string postalCode, string country)
    {
        return new Address(street, city, province, postalCode, country);
    }

    public bool Equals(Address? other)
    {
        if (other is null) return false;
        return Street == other.Street
            && City == other.City
            && Province == other.Province
            && PostalCode == other.PostalCode
            && Country == other.Country;
    }

    public override bool Equals(object? obj) => Equals(obj as Address);

    public override int GetHashCode() => HashCode.Combine(Street, City, Province, PostalCode, Country);

    public override string ToString() => $"{Street}, {City}, {Province} {PostalCode}, {Country}";
}
