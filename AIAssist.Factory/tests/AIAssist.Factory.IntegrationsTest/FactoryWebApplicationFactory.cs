using AIAssist.Factory.Persistence.DatabaseContext;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Testcontainers.MsSql;

namespace AIAssist.Factory.IntegrationsTest;

/// <summary>
/// Custom WebApplicationFactory that uses Testcontainers for SQL Server.
/// This factory replaces the default database with a containerized SQL Server instance.
/// </summary>
public class FactoryWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly MsSqlContainer _msSqlContainer = new MsSqlBuilder()
        .WithImage("mcr.microsoft.com/mssql/server:2022-latest")
        .Build();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            // Remove the existing DbContext registration
            services.RemoveAll<DbContextOptions<AppDatabaseContext>>();
            services.RemoveAll<AppDatabaseContext>();

            // Add DbContext with Testcontainer connection string, specifying custom database name
            services.AddDbContext<AppDatabaseContext>(options =>
            {
                // Modify connection string to use 'aiassist-db' instead of 'master'
                var connectionString = _msSqlContainer.GetConnectionString()
                    .Replace("Database=master", "Database=aiassist-db");
                options.UseSqlServer(connectionString);
            });

            // Build the service provider and ensure database is created
            var serviceProvider = services.BuildServiceProvider();
            using var scope = serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDatabaseContext>();
            dbContext.Database.EnsureCreated();
        });
    }

    public async ValueTask InitializeAsync()
    {
        await _msSqlContainer.StartAsync();
    }

    public new async Task DisposeAsync()
    {
        await _msSqlContainer.DisposeAsync();
        await base.DisposeAsync();
    }
}