using System.Reflection;
using Order.Domain.Exceptions;
using Order.Domain.ValueObjects;

namespace Order.Domain.Tests.ValueObjects;

public class AddressTests
{
    // the four fields have the same rules, so the tests run for each of them
    private static Address Create(string field, string? value) => field switch
    {
        "line" => new Address(value!, "Kadıköy", "İstanbul", "34710"),
        "district" => new Address("Atatürk Cd. 5", value!, "İstanbul", "34710"),
        "city" => new Address("Atatürk Cd. 5", "Kadıköy", value!, "34710"),
        "zipCode" => new Address("Atatürk Cd. 5", "Kadıköy", "İstanbul", value!),
        _ => throw new ArgumentException(field)
    };

    private static string ValueOf(string field, Address address) => field switch
    {
        "line" => address.Line,
        "district" => address.District,
        "city" => address.City,
        _ => address.ZipCode
    };

    private static (string Name, int MaxLength) Rule(string field) => field switch
    {
        "line" => ("The address line", Address.LineMaxLength),
        "district" => ("The district", Address.DistrictMaxLength),
        "city" => ("The city", Address.CityMaxLength),
        _ => ("The zip code", Address.ZipCodeMaxLength)
    };

    [Fact]
    public void Valid_address_keeps_its_values()
    {
        var address = new Address("Atatürk Cd. 5", "Kadıköy", "İstanbul", "34710");

        Assert.Equal("Atatürk Cd. 5", address.Line);
        Assert.Equal("Kadıköy", address.District);
        Assert.Equal("İstanbul", address.City);
        Assert.Equal("34710", address.ZipCode);
    }

    [Fact]
    public void Values_are_trimmed()
    {
        var address = new Address("  Atatürk Cd. 5  ", " Kadıköy", "İstanbul ", "  34710 ");

        Assert.Equal("Atatürk Cd. 5", address.Line);
        Assert.Equal("Kadıköy", address.District);
        Assert.Equal("İstanbul", address.City);
        Assert.Equal("34710", address.ZipCode);
    }

    [Theory]
    [InlineData("line")]
    [InlineData("district")]
    [InlineData("city")]
    [InlineData("zipCode")]
    public void Empty_field_is_refused(string field)
    {
        var (name, _) = Rule(field);

        // null, empty and only spaces: all of them mean "no value"
        foreach (var empty in new string?[] { null, "", "   " })
        {
            var exception = Assert.Throws<DomainException>(() => Create(field, empty));

            Assert.Equal($"{name} is required", exception.Message);
        }
    }

    [Theory]
    [InlineData("line")]
    [InlineData("district")]
    [InlineData("city")]
    [InlineData("zipCode")]
    public void Field_with_the_maximum_length_is_accepted(string field)
    {
        var (_, maxLength) = Rule(field);
        var value = new string('a', maxLength);

        Assert.Equal(value, ValueOf(field, Create(field, value)));
    }

    [Theory]
    [InlineData("line")]
    [InlineData("district")]
    [InlineData("city")]
    [InlineData("zipCode")]
    public void Field_longer_than_the_maximum_is_refused(string field)
    {
        var (name, maxLength) = Rule(field);

        var exception = Assert.Throws<DomainException>(() => Create(field, new string('a', maxLength + 1)));

        Assert.Equal($"{name} can't be longer than {maxLength} characters", exception.Message);
    }

    [Fact]
    public void The_length_limit_is_checked_after_trimming()
    {
        // 100 letters and spaces around them: the city is 100 characters long, not 104
        var city = new string('a', Address.CityMaxLength);

        var address = new Address("Atatürk Cd. 5", "Kadıköy", $"  {city}  ", "34710");

        Assert.Equal(city, address.City);
    }

    [Fact]
    public void Addresses_with_the_same_fields_are_equal_even_if_the_spaces_differ()
    {
        var first = new Address("Atatürk Cd. 5", "Kadıköy", "İstanbul", "34710");
        var second = new Address("  Atatürk Cd. 5 ", "Kadıköy", "İstanbul", "34710");

        Assert.Equal(first, second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void Addresses_with_a_different_field_are_not_equal()
    {
        var first = new Address("Atatürk Cd. 5", "Kadıköy", "İstanbul", "34710");
        var second = new Address("Atatürk Cd. 5", "Kadıköy", "Ankara", "34710");

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Address_can_not_be_changed_after_it_is_created()
    {
        var settableProperties = typeof(Address)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(property => property.SetMethod is not null)
            .Select(property => property.Name);

        Assert.Empty(settableProperties);
    }
}
