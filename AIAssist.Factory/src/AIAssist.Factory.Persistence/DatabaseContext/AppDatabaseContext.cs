using AIAssist.Shared.Persistence.DatabaseContext;
using Microsoft.EntityFrameworkCore;

namespace AIAssist.Factory.Persistence.DatabaseContext;

/// <summary>
/// Database context for Factory service.
/// Inherits common audit functionality from BaseAppDatabaseContext.
/// </summary>
public sealed class AppDatabaseContext(DbContextOptions<AppDatabaseContext> options)
    : BaseAppDatabaseContext<AppDatabaseContext>(options)
{
    // DbSets for entities
}