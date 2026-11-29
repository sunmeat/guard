using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Sunmeat.Guard.AspNetCore;

/// <summary>Opt-in ASP.NET Core integration for validation and Problem Details.</summary>
public static class GuardWebExtensions
{
    /// <summary>Registers default Guard options without replacing existing registrations.</summary>
    public static IServiceCollection AddGuard(this IServiceCollection services, GuardOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.TryAddSingleton(options ?? new GuardOptions());
        return services;
    }

    /// <summary>Registers a specific immutable validator for a request model.</summary>
    public static IServiceCollection AddGuardValidator<T>(this IServiceCollection services, GuardValidator<T> validator)
    {
        ArgumentNullException.ThrowIfNull(validator);
        return services.AddSingleton(validator);
    }

    /// <summary>Validates a bound argument with a registered validator before invoking a Minimal API handler.</summary>
    public static RouteHandlerBuilder ValidateWithGuard<T>(this RouteHandlerBuilder endpoint)
    {
        ArgumentNullException.ThrowIfNull(endpoint);
        return endpoint.AddEndpointFilterFactory((factory, next) =>
        {
            var indices = factory.MethodInfo.GetParameters()
                .Where(parameter => parameter.ParameterType == typeof(T)).Select(parameter => parameter.Position).ToArray();
            if (indices.Length != 1)
                throw new InvalidOperationException("A Guard endpoint requires exactly one argument of its registered model type.");

            return async context =>
            {
                var http = context.HttpContext;
                var services = http.RequestServices;
                var validator = services.GetRequiredService<GuardValidator<T>>();
                var result = await validator.ValidateAsync(context.GetArgument<T>(indices[0]),
                    services.GetService<GuardOptions>(), http.RequestAborted).ConfigureAwait(false);
                return result.IsValid ? await next(context).ConfigureAwait(false) : result.ToHttpValidationProblem();
            };
        });
    }

    /// <summary>Converts diagnostics to a Minimal API validation problem.</summary>
    public static IResult ToHttpValidationProblem(this ValidationResult result)
    {
        ArgumentNullException.ThrowIfNull(result);
        return Results.ValidationProblem(result.ToDictionary());
    }

    /// <summary>Converts diagnostics to a Bad Request response for MVC or Razor Pages.</summary>
    public static BadRequestObjectResult ToMvcValidationProblem(this ValidationResult result)
    {
        ArgumentNullException.ThrowIfNull(result);
        return new BadRequestObjectResult(new ValidationProblemDetails(result.ToDictionary())
        {
            Status = StatusCodes.Status400BadRequest
        });
    }
}
