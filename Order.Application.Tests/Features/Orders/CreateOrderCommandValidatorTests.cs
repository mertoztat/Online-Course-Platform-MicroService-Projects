using Order.Application.Features.Orders.Create;
using Order.Domain.ValueObjects;

namespace Order.Application.Tests.Features.Orders;

public class CreateOrderCommandValidatorTests
{
    private readonly CreateOrderCommandValidator _validator = new();

    private static readonly AddressDto ValidAddress = new("Atatürk Cd. 5", "Kadıköy", "İstanbul", "34710");

    private static CreateOrderCommand WithAddress(AddressDto address) => new(Guid.NewGuid(), address);

    private static AddressDto WithField(string field, string value) => field switch
    {
        "Line" => ValidAddress with { Line = value },
        "District" => ValidAddress with { District = value },
        "City" => ValidAddress with { City = value },
        "ZipCode" => ValidAddress with { ZipCode = value },
        _ => throw new ArgumentOutOfRangeException(nameof(field))
    };

    private static int MaxLength(string field) => field switch
    {
        "Line" => Address.LineMaxLength,
        "District" => Address.DistrictMaxLength,
        "City" => Address.CityMaxLength,
        "ZipCode" => Address.ZipCodeMaxLength,
        _ => throw new ArgumentOutOfRangeException(nameof(field))
    };

    [Fact]
    public void A_valid_command_passes()
    {
        Assert.True(_validator.Validate(WithAddress(ValidAddress)).IsValid);
    }

    [Fact]
    public void The_buyer_is_required()
    {
        var result = _validator.Validate(new CreateOrderCommand(Guid.Empty, ValidAddress));

        Assert.Equal("BuyerId", Assert.Single(result.Errors).PropertyName);
    }

    [Fact]
    public void The_address_is_required()
    {
        var result = _validator.Validate(new CreateOrderCommand(Guid.NewGuid(), null!));

        Assert.Equal("Address", Assert.Single(result.Errors).PropertyName);
    }

    [Theory]
    [InlineData("Line", "")]
    [InlineData("Line", "   ")]
    [InlineData("District", "")]
    [InlineData("City", "   ")]
    [InlineData("ZipCode", "")]
    public void Every_field_of_the_address_is_required(string field, string value)
    {
        var result = _validator.Validate(WithAddress(WithField(field, value)));

        var error = Assert.Single(result.Errors);
        Assert.Equal($"Address.{field}", error.PropertyName);
        Assert.EndsWith("is required", error.ErrorMessage);
    }

    [Theory]
    [InlineData("Line")]
    [InlineData("District")]
    [InlineData("City")]
    [InlineData("ZipCode")]
    public void A_field_can_be_as_long_as_the_limit_of_the_address(string field)
    {
        var result = _validator.Validate(WithAddress(WithField(field, new string('a', MaxLength(field)))));

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData("Line")]
    [InlineData("District")]
    [InlineData("City")]
    [InlineData("ZipCode")]
    public void A_field_longer_than_the_limit_of_the_address_is_refused(string field)
    {
        var result = _validator.Validate(WithAddress(WithField(field, new string('a', MaxLength(field) + 1))));

        Assert.Equal($"Address.{field}", Assert.Single(result.Errors).PropertyName);
    }

    [Fact]
    public void The_spaces_around_a_field_do_not_count_for_its_length()
    {
        var line = "  " + new string('a', Address.LineMaxLength) + "  ";

        Assert.True(_validator.Validate(WithAddress(ValidAddress with { Line = line })).IsValid);
    }
}
