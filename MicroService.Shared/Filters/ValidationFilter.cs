using FluentValidation;
using MicroService.Shared.Extension;
using Microsoft.AspNetCore.Http;

namespace MicroService.Shared.Filters;

// Endpoint filter: validates the endpoint argument of type T before the handler runs.
// Usage: app.MapPost(...).AddEndpointFilter<ValidationFilter<MyRequest>>();
public class ValidationFilter<T>(IValidator<T> validator) : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        
        var model = context.Arguments.OfType<T>().FirstOrDefault();
        if (model is null)
            return await next(context);
        
        var validation = await validator.ValidateAsync(model, context.HttpContext.RequestAborted);
        if (validation.IsValid)
            return await next(context);
        
        IDictionary<string, object?> errors = validation.Errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(g => g.Key, object? (g) => g.Select(e => e.ErrorMessage).Distinct().ToArray());
        
        return ServiceResult.ErrorFromValidation(errors).ToResult();
    }
}
