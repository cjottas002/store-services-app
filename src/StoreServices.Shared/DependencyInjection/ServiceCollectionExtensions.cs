using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using StoreServices.Shared.Behaviors;
using StoreServices.Shared.ErrorHandling;

namespace StoreServices.Shared.DependencyInjection;

public static class ServiceCollectionExtensions
{
    /// <summary>Registra los handlers y validadores del ensamblado y la gestión común de errores.</summary>
    public static IServiceCollection AddApplication(this IServiceCollection services, Assembly assembly)
    {
        services.AddValidatorsFromAssembly(assembly);
        services.AddMediatR(configuration =>
        {
            configuration.RegisterServicesFromAssembly(assembly);
            configuration.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });

        services.AddProblemDetails();
        services.AddExceptionHandler<ValidationExceptionHandler>();

        return services;
    }
}
