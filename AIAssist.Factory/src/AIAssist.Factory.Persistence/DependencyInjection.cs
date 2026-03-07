using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using AIAssist.Factory.Persistence.DatabaseContext;

namespace AIAssist.Factory.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDatabaseContext>(options =>
        {
            // Aspire injects connection strings with the resource name from AppHost
            // In AppHost.cs, you have: .AddDatabase(sqlAppDbName)
            // Use the database name from configuration or use the resource name directly
            var connectionString =
                configuration.GetConnectionString(configuration["Parameters:sql-db-name"] ?? "appdb");
            options.UseSqlServer(connectionString);
        });

        // Register CRUD repository with DbContext, Model, and Entity

        // Register mappers
        

        return services;
    }
}