using System.Reflection;
using AIAssist.Shared.Application;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AIAssist.Factory.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
    {
        // Add registrations and services from the shared application layer
        services.AddSharedApplication(Assembly.GetExecutingAssembly(), configuration);

        return services;
    }
}