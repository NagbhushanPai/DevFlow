using DevFlow.Application.Common.Interfaces;
using DevFlow.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Testcontainers.PostgreSql;

namespace DevFlow.IntegrationTests;

/// <summary>
/// Boots the API against a real PostgreSQL container. One container is shared across all test
/// classes; each factory instance gets its own database in it, so parallel classes stay isolated.
/// Migrations run once per database at first use.
/// </summary>
public sealed class CustomWebApplicationFactory
    : WebApplicationFactory<Program>, IAsyncLifetime
{
    private static readonly SemaphoreSlim ContainerGate = new(1, 1);
    private static PostgreSqlContainer? Container;
    private static string? ContainerConnectionString;
    private static volatile bool ContainerStarted;

    private readonly string _databaseName =
        $"devflow_tests_{Guid.NewGuid():N}"[..40];

    static CustomWebApplicationFactory()
    {
        // Keep the container's lifetime tied to the test process.
        AppDomain.CurrentDomain.ProcessExit += (_, _) =>
        {
            try { Container?.StopAsync(CancellationToken.None).GetAwaiter().GetResult(); }
            catch { /* best effort */ }
        };
    }

    public async Task InitializeAsync()
    {
        await ContainerGate.WaitAsync();
        try
        {
            // The whole build+start sequence runs under the gate: a second caller must never
            // observe a half-started container and call StartAsync concurrently (Docker 409).
            Container ??= new PostgreSqlBuilder("postgres:17-alpine")
                .WithDatabase("devflow_tests")
                .WithUsername("postgres")
                .WithPassword("test-password-123")
                .Build();

            if (!ContainerStarted)
            {
                await Container.StartAsync();
                ContainerConnectionString = Container.GetConnectionString();
                ContainerStarted = true;
            }
        }
        finally
        {
            ContainerGate.Release();
        }

        // Create this factory's database and apply real migrations once.
        var adminOptions = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql(ContainerConnectionString)
            .Options;
        await using var admin = new ApplicationDbContext(adminOptions);
        // _databaseName is a generated [a-z0-9_] identifier (Guid suffix), never user input.
#pragma warning disable EF1002 // Raw SQL is required for CREATE DATABASE (identifiers can't be parameterized)
        await admin.Database.ExecuteSqlRawAsync($"""CREATE DATABASE "{_databaseName}" """);
#pragma warning restore EF1002

        var dbOptions = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql(DatabaseConnectionString)
            .Options;
        await using var db = new ApplicationDbContext(dbOptions);
        await db.Database.MigrateAsync();
    }

    public new Task DisposeAsync() => Task.CompletedTask;

    private string DatabaseConnectionString =>
        new Npgsql.NpgsqlConnectionStringBuilder(ContainerConnectionString) { Database = _databaseName }.ConnectionString;

    protected override void ConfigureWebHost(
        IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        // UseSetting values are visible while Program.cs builds its services (ConfigureAppConfiguration is
        // applied too late for values read before builder.Build()).
        builder.UseSetting("ConnectionStrings:DefaultConnection", DatabaseConnectionString);
        builder.UseSetting("HttpsRedirection:Enabled", "false");
        builder.UseSetting("RateLimiting:PermitLimitPerMinute", "100000");
        builder.UseSetting("RateLimiting:AuthPermitLimitPerMinute", "100000");

        builder.ConfigureAppConfiguration((context, config) =>
        {
            config.SetBasePath(AppContext.BaseDirectory);

            config.AddJsonFile(
                "appsettings.Testing.json",
                optional: false,
                reloadOnChange: false);

            config.AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    [$"{DevFlow.Infrastructure.Authentication.JwtSettings.SectionName}:Secret"] =
                        "DevFlowIntegrationTestsSecretKey12345678901234567890",
                    [$"{DevFlow.Infrastructure.Authentication.JwtSettings.SectionName}:Issuer"] =
                        "DevFlow",
                    [$"{DevFlow.Infrastructure.Authentication.JwtSettings.SectionName}:Audience"] =
                        "DevFlow",
                    [$"{DevFlow.Infrastructure.Authentication.JwtSettings.SectionName}:ExpirationInMinutes"] =
                        "60"
                });
        });

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<
                DbContextOptions<ApplicationDbContext>>();

            services.RemoveAll<
                IDbContextOptionsConfiguration<ApplicationDbContext>>();

            services.AddDbContext<ApplicationDbContext>(
                options => options.UseNpgsql(DatabaseConnectionString));

            services.RemoveAll<IFileStorageService>();
            services.AddSingleton<IFileStorageService, FakeFileStorageService>();
            services.RemoveAll<IGitHubIntegrationService>();
            services.AddSingleton<IGitHubIntegrationService, FakeGitHubIntegrationService>();
        });
    }
}
