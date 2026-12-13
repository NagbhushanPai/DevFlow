using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DevFlow.Infrastructure.Persistence;

/// <summary>
/// Design-time factory so `dotnet ef` can scaffold/apply migrations without booting the API
/// (which requires a valid JWT secret etc.). Connection string comes from
/// <c>ConnectionStrings__DefaultConnection</c>; falls back to a dummy local string for scaffolding.
/// For Neon, use the DIRECT (non-pooler) endpoint for migrations.
/// </summary>
public sealed class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? "Host=localhost;Port=5432;Database=devflow_design;Username=postgres;Password=postgres";

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql(PostgresConnectionString.Normalize(connectionString))
            .Options;

        return new ApplicationDbContext(options);
    }
}
