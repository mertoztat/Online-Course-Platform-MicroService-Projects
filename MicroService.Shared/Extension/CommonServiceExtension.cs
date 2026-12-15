using FluentValidation;
using MicroService.Shared.Behaviors;
using Microsoft.Extensions.DependencyInjection;

namespace MicroService.Shared.Extension;

public static class CommonServiceExtension
{
    public static IServiceCollection AddCommonServiceExtension(this IServiceCollection services, Type assembly)
    {
        services.AddHttpContextAccessor();
        services.AddMediatR(x =>
        {
            x.RegisterServicesFromAssemblyContaining(assembly);
            x.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });
        
        services.AddValidatorsFromAssemblyContaining(assembly);
        services.AddAutoMapper(assembly);
        
        return services;
    }
}