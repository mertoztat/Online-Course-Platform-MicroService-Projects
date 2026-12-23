using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace Order.Infrastructure.Options;

public class PaymentOptionsValidator(IHostEnvironment environment) : IValidateOptions<PaymentOptions>
{
    public ValidateOptionsResult Validate(string? name, PaymentOptions options)
    {
        if (!options.UseMock)
        {
            return ValidateOptionsResult.Fail("The real payment service is not written yet: set PaymentOptions:UseMock to true (Development only)");
        }

        if (!environment.IsDevelopment())
        {
            return ValidateOptionsResult.Fail($"The mock payment service can only be used in Development, this is {environment.EnvironmentName}");
        }

        return ValidateOptionsResult.Success;
    }
}
