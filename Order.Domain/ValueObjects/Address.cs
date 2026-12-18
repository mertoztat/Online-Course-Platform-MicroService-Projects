using Order.Domain.Exceptions;

namespace Order.Domain.ValueObjects;

// the address of an order. It is a copy of the address the buyer had at the time of the order:
// it belongs to the order, so changing the address of the buyer later never changes an old order.
// All the fields are required and can't be changed after the address is created
public sealed record Address
{
    // public: the database columns of the infrastructure layer and the validators of the application layer use the same limits
    public const int LineMaxLength = 250;
    public const int DistrictMaxLength = 100;
    public const int CityMaxLength = 100;
    public const int ZipCodeMaxLength = 10;

    public Address(string line, string district, string city, string zipCode)
    {
        Line = Required(line, "The address line", LineMaxLength);
        District = Required(district, "The district", DistrictMaxLength);
        City = Required(city, "The city", CityMaxLength);
        ZipCode = Required(zipCode, "The zip code", ZipCodeMaxLength);
    }

    public string Line { get; }

    public string District { get; }

    public string City { get; }

    public string ZipCode { get; }

    private static string Required(string? value, string fieldName, int maxLength)
    {
        var trimmedValue = value?.Trim();

        if (string.IsNullOrEmpty(trimmedValue))
        {
            throw new DomainException($"{fieldName} is required");
        }

        if (trimmedValue.Length > maxLength)
        {
            throw new DomainException($"{fieldName} can't be longer than {maxLength} characters");
        }

        return trimmedValue;
    }
}
