using System.Globalization;
using System.Text.Json.Serialization;
using AIAssist.Shared.API.Controllers;
using AIAssist.Shared.API.Middlewares;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.Extensions.DependencyInjection;

namespace AIAssist.Shared.API;

public static class DependencyInjection
{
    public static void AddSharedApi(this IServiceCollection services)
    {
        // Set Danish culture globally
        var cultureInfo = new CultureInfo("da-DK");
        CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
        CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;

        // Global Exception Handler
        services.AddProblemDetails(configure =>
        {
            configure.CustomizeProblemDetails = context =>
            {
                context.ProblemDetails.Extensions["traceId"] = context.HttpContext.TraceIdentifier;
            };
        });

        services.AddExceptionHandler<ValidationExceptionHandler>();
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();

        services.AddHttpContextAccessor();

        services
            .AddOpenApi()
            .AddOpenApi().AddEndpointsApiExplorer();

        // Add Controllers with JSON support
        services.AddControllers(options =>
            {
                options.Conventions.Add(new RouteTokenTransformerConvention(new LowerCaseParameterTransformer()));
            })
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            });
    }
}