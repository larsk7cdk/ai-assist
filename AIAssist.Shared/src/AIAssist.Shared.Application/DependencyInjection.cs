using System.Reflection;
using AIAssist.Shared.Application.Extensions;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AIAssist.Shared.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddSharedApplication(this IServiceCollection services,
        Assembly assembly,
        IConfiguration configuration)
    {
        // Register IRequestHandlers handlers
        services.AddRequestHandlersFromAssembly(assembly);

        // Add validation
        services
            .AddFluentValidationAutoValidation(cfg => { cfg.DisableDataAnnotationsValidation = true; })
            .AddValidatorsFromAssembly(assembly);

        return services;
    }
}