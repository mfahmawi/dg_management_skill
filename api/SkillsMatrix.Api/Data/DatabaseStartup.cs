using Microsoft.EntityFrameworkCore;
using SkillsMatrix.Api.Data.Seed;

namespace SkillsMatrix.Api.Data;

public static class DatabaseStartup
{
    /// <summary>
    /// When Database:MigrateOnStartup is true (Development only, via appsettings.Development.json),
    /// apply pending migrations and load the sample employees. Production uses explicit migrations.
    /// </summary>
    public static async Task MigrateAndSeedForDevelopmentAsync(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment() || !app.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
        {
            return;
        }

        await using var scope = app.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync(app.Lifetime.ApplicationStopping);
        await scope.ServiceProvider.GetRequiredService<DevDataSeeder>().SeedAsync(app.Lifetime.ApplicationStopping);
    }
}
