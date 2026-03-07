using FluentValidation;

namespace AIAssist.Factory.API;

public static class DependencyInjection
{
    public static IServiceCollection AddApi(this IServiceCollection services)
    {
        // Register all validators from the API assembly
        services.AddValidatorsFromAssemblyContaining<Program>();

        return services;
    }
}

