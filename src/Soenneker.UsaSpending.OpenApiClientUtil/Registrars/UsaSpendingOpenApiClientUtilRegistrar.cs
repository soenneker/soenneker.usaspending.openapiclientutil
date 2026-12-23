using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.UsaSpending.HttpClients.Registrars;
using Soenneker.UsaSpending.OpenApiClientUtil.Abstract;

namespace Soenneker.UsaSpending.OpenApiClientUtil.Registrars;

/// <summary>
/// Registers the OpenAPI client utility for dependency injection.
/// </summary>
public static class UsaSpendingOpenApiClientUtilRegistrar
{
    /// <summary>
    /// Adds <see cref="UsaSpendingOpenApiClientUtil"/> as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddUsaSpendingOpenApiClientUtilAsSingleton(this IServiceCollection services)
    {
        services.AddUsaSpendingOpenApiHttpClientAsSingleton()
                .TryAddSingleton<IUsaSpendingOpenApiClientUtil, UsaSpendingOpenApiClientUtil>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="UsaSpendingOpenApiClientUtil"/> as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddUsaSpendingOpenApiClientUtilAsScoped(this IServiceCollection services)
    {
        services.AddUsaSpendingOpenApiHttpClientAsSingleton()
                .TryAddScoped<IUsaSpendingOpenApiClientUtil, UsaSpendingOpenApiClientUtil>();

        return services;
    }
}
