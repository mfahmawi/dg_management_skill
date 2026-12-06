using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SkillsMatrix.Api.Auth;
using SkillsMatrix.Api.Data;
using Testcontainers.MsSql;

namespace SkillsMatrix.Api.Tests.Infrastructure;

/// <summary>
/// Runs the API against a real SQL Server in Docker (Testcontainers), not LocalDB,
/// so tests run on Linux/CI and check real SQL Server constraints.
/// One container per test run; each factory (one per xUnit collection) gets its own database,
/// so collections that change data do not affect each other.
/// Startup applies migrations and the dev seed, the same path as `dotnet run`.
/// </summary>
public sealed class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private static readonly MsSqlContainer Sql = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest").Build();
    private static readonly Lazy<Task> SqlStarted = new(() => Sql.StartAsync());

    private string _connectionString = "";

    public async Task InitializeAsync()
    {
        await SqlStarted.Value;
        _connectionString = new SqlConnectionStringBuilder(Sql.GetConnectionString())
        {
            InitialCatalog = $"SkillsMatrix_{Guid.NewGuid():N}",
        }.ConnectionString;
    }

    // Testcontainers removes the container when the test process ends.
    public new Task DisposeAsync() => base.DisposeAsync().AsTask();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:SkillsMatrix"] = _connectionString,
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

/// <summary>Catalog tests change the catalog, so they get their own database.</summary>
[CollectionDefinition(Name)]
public sealed class CatalogCollection : ICollectionFixture<ApiFactory>
{
    public const string Name = "Catalog";
}
