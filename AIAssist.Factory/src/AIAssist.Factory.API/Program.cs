using System.Reflection;
using AIAssist.Factory.API;
using AIAssist.Factory.Application;
using AIAssist.Factory.Infrastructure;
using AIAssist.Factory.Persistence;
using AIAssist.ServiceDefaults;
using AIAssist.Shared.API;
using AIAssist.Shared.API.Middlewares;
using Microsoft.OpenApi;

using var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());
var logger = loggerFactory.CreateLogger<AIAssist.Factory.API.Program>();

logger.LogInformation("Starting AI Assist Factory API");

var builder = WebApplication.CreateBuilder(args);

// Add Aspire Service Defaults (includes health checks, service discovery, etc.)
builder.AddServiceDefaults();

// Load and bind configuration
var configuration = builder.Configuration;

// Add Application services to the container.
builder.Services
    .AddApi()
    .AddApplication(configuration)
    .AddInfrastructure(configuration)
    .AddPersistence(configuration)
    .AddSharedApi();

// Add Swagger
builder.Services
    .AddSwaggerGen(options =>
    {
        options.SwaggerDoc("v1", new OpenApiInfo
        {
            Version = "v1",
            Title = "AI Assist API",
            Description = "ASP.NET Core Web API for AI Assist Factory API",
        });

        var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
        var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

        options.IncludeXmlComments(xmlPath);
    });

// Build the application 
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();

// Redirect root to Swagger UI in development
    app.MapGet("/", () => Results.Redirect("/swagger/index.html")).ExcludeFromDescription();
}

// Add Middleware
app.UseMiddleware<ExceptionMiddleware>();

// Redirect HTTP requests to HTTPS
// app.UseHttpsRedirection();

// Use HTTP Strict Transport Security Protocol
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

// CORS configuration - must be before routing
app.UseCors(x =>
{
    x.AllowAnyHeader();
    x.WithMethods("OPTIONS", "GET", "POST", "PUT", "DELETE");
    x.WithOrigins("http://");
    x.AllowCredentials();
});

// Enable authentication and authorization
app.UseAuthentication();
app.UseAuthorization();

// Enable routing, needed when using controllers
app.UseRouting();

// Use controllers as endpoints
app.MapControllers();

// Map Aspire default endpoints (health checks, etc.)
app.MapDefaultEndpoints();

// Run the application
try
{
    await app.RunAsync();
}
catch (Exception e)
{
    logger.LogError("Application error: {Message}", e.Message);
}
finally
{
    logger.LogInformation("Shutting down AI Assist Factory API");
}

// Make Program class accessible to integration tests
namespace AIAssist.Factory.API
{
    public partial class Program
    {
    }
}