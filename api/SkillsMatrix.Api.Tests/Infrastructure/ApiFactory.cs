using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SkillsMatrix.Api.Auth;
using SkillsMatrix.Api.Data;
using Testcontainers.MsSql;

namespace SkillsMatrix.Api.Tests.Infrastructure;

/// <summary>
/// Runs the API against a real SQL Server in Docker (Testcontainers), not LocalDB,
/// so tests run on Linux/CI and check real SQL Server constraints.
/// Startup applies migrations and the dev seed, the same path as `dotnet run`.
/// </summary>
public sealed class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly MsSqlContainer _sql = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest").Build();

    public async Task InitializeAsync() => await _sql.StartAsync();

    public new async Task DisposeAsync()
    {
        await base.DisposeAsync();
        await _sql.DisposeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:SkillsMatrix"] = _sql.GetConnectionString(),
            ["Database:MigrateOnStartup"] = "true",
        }));
    }

    /// <summary>An HTTP client signed in (dev login) as the seeded employee with this email.</summary>
    public async Task<HttpClient> CreateClientAsAsync(string email)
    {
        var (scope, db) = CreateDb();
        await using var _ = scope;
        var id = await db.Employees.Where(e => e.Email == email).Select(e => e.Id).SingleAsync();
        var client = CreateClient();
        client.DefaultRequestHeaders.Add(DevAuthHandler.HeaderName, id.ToString());
        return client;
    }

    /// <summary>A scope with its own AppDbContext. Dispose it after the test.</summary>
    public (AsyncServiceScope Scope, AppDbContext Db) CreateDb()
    {
        var scope = Services.CreateAsyncScope();
        return (scope, scope.ServiceProvider.GetRequiredService<AppDbContext>());
    }
}

[CollectionDefinition(Name)]
public sealed class DatabaseCollection : ICollectionFixture<ApiFactory>
{
    public const string Name = "Database";
}
