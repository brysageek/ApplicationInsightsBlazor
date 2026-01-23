using Brysageek.ApplicationInsights.Blazor.Wasm.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Brysageek.ApplicationInsights.Blazor.Wasm.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationInsights(this IServiceCollection services)
    {
        services.AddScoped<IApplicationInsightsService, ApplicationInsightsService>();
        return services;
    }
}
