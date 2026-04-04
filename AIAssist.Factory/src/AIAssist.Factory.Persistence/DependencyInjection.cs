using AIAssist.Factory.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using AIAssist.Factory.Persistence.DatabaseContext;
using AIAssist.Factory.Persistence.Entities;
using AIAssist.Factory.Persistence.Mappers;
using AIAssist.Shared.Application.Interfaces;
using AIAssist.Shared.Persistence.Interfaces;
using AIAssist.Shared.Persistence.Repositories;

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
        // Register CRUD repository with DbContext, Model, and Entity
        services.AddScoped<ICrudRepository<ToDoModel>, CrudRepository<AppDatabaseContext, ToDoModel, ToDoEntity>>();

        // Register mappers
        services.AddScoped<IEntityMapper<ToDoModel, ToDoEntity>, ToDoMapper>();

        return services;
    }
}