using Microsoft.Extensions.Options;

namespace Payment.API.Options;

public class PaymentProviderOptionsValidator(IHostEnvironment environment) : IValidateOptions<PaymentProviderOptions>
{
    public ValidateOptionsResult Validate(string? name, PaymentProviderOptions options)
    {
        if (!options.UseMock)
        {
            return ValidateOptionsResult.Fail(
                "The real payment provider is not written yet: set PaymentProviderOptions:UseMock to true (Development only)");
        }

        if (!environment.IsDevelopment())
        {
            return ValidateOptionsResult.Fail(
                $"The mock payment provider can only be used in Development, this is {environment.EnvironmentName}");
        }

        return ValidateOptionsResult.Success;
    }
}
