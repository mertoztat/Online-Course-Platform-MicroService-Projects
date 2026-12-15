using System.Reflection;
using FluentValidation;
using MediatR;

namespace MicroService.Shared.Behaviors;

// Runs every registered IValidator<TRequest> before the handler.
// On failure the handler is skipped and a 400 ServiceResult is returned.
public class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
    where TResponse : ServiceResult
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var validatorList = validators.ToList();
        if (validatorList.Count == 0)
            return await next();

        var context = new ValidationContext<TRequest>(request);
        var results = await Task.WhenAll(validatorList.Select(v => v.ValidateAsync(context, cancellationToken)));

        var failures = results.SelectMany(r => r.Errors).Where(f => f is not null).ToList();
        if (failures.Count == 0)
            return await next();

        IDictionary<string, object?> errors = failures
            .GroupBy(f => f.PropertyName)
            .ToDictionary(g => g.Key, object? (g) => g.Select(f => f.ErrorMessage).Distinct().ToArray());

        // TResponse is ServiceResult or ServiceResult<X>: call the matching static factory
        var factory = typeof(TResponse).GetMethod(
            nameof(ServiceResult.ErrorFromValidation),
            BindingFlags.Public | BindingFlags.Static,
            [typeof(IDictionary<string, object?>)])!;

        return (TResponse)factory.Invoke(null, [errors])!;
    }
}
