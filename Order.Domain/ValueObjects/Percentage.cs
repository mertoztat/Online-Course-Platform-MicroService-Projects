using Order.Domain.Exceptions;

namespace Order.Domain.ValueObjects;

// a value between 0 and 100 with at most 2 decimal places (20 => 20%).
// It can't be created with a wrong value, so every Percentage that exists in the system is already valid
public readonly record struct Percentage
{
    public Percentage(decimal value)
    {
        if (value is < 0 or > 100)
        {
            throw new DomainException("The percentage must be between 0 and 100");
        }

        if (value != Math.Round(value, 2))
        {
            throw new DomainException("The percentage can have at most 2 decimal places");
        }

        Value = value;
    }

    public decimal Value { get; }
}
