using System.Globalization;
using Order.Domain.Exceptions;
using Order.Domain.ValueObjects;

namespace Order.Domain.Tests.ValueObjects;

// the values are written as text and read with decimal.Parse: an attribute can't hold a decimal,
// and a double would only be an approximation of numbers like 12.345
public class PercentageTests
{
    private static decimal D(string value) => decimal.Parse(value, CultureInfo.InvariantCulture);

    [Theory]
    [InlineData("0")]
    [InlineData("20")]
    [InlineData("12.5")]
    [InlineData("99.99")]
    [InlineData("100")]
    public void Valid_value_is_accepted(string value)
    {
        var percentage = new Percentage(D(value));

        Assert.Equal(D(value), percentage.Value);
    }

    [Theory]
    [InlineData("-1")]
    [InlineData("-0.01")]
    [InlineData("100.01")]
    [InlineData("150")]
    public void Value_out_of_the_range_is_refused(string value)
    {
        var exception = Assert.Throws<DomainException>(() => new Percentage(D(value)));

        Assert.Equal("The percentage must be between 0 and 100", exception.Message);
    }

    [Theory]
    [InlineData("12.345")]
    [InlineData("0.001")]
    [InlineData("99.999")]
    public void More_than_two_decimals_is_refused_not_rounded(string value)
    {
        var exception = Assert.Throws<DomainException>(() => new Percentage(D(value)));

        Assert.Equal("The percentage can have at most 2 decimal places", exception.Message);
    }

    [Fact]
    public void Two_percentages_with_the_same_value_are_equal()
    {
        // 20 and 20.00 are the same value
        Assert.Equal(new Percentage(20m), new Percentage(20.00m));
        Assert.True(new Percentage(20m) == new Percentage(20.00m));
    }

    [Fact]
    public void Two_percentages_with_different_values_are_not_equal()
    {
        Assert.NotEqual(new Percentage(20m), new Percentage(25m));
    }

    [Fact]
    public void Default_percentage_is_zero_which_is_a_valid_value()
    {
        // a struct can be created without its constructor (default), so the default has to be valid: 0% is
        Assert.Equal(0m, default(Percentage).Value);
    }
}
