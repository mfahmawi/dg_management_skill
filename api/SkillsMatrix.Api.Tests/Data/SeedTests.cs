using Microsoft.EntityFrameworkCore;
using SkillsMatrix.Api.Data.Seed;
using SkillsMatrix.Api.Tests.Infrastructure;

namespace SkillsMatrix.Api.Tests.Data;

[Collection(DatabaseCollection.Name)]
public sealed class SeedTests(ApiFactory factory)
{
    [Fact]
    public async Task Migrations_are_all_applied()
    {
        var (scope, db) = factory.CreateDb();
        await using var _ = scope;

        var pending = await db.Database.GetPendingMigrationsAsync();

        Assert.Empty(pending);
    }

    [Fact]
    public async Task Catalog_and_role_profiles_are_seeded()
    {
        var (scope, db) = factory.CreateDb();
        await using var _ = scope;

        Assert.Equal(5, await db.SkillCategories.CountAsync());
        Assert.Equal(30, await db.Skills.CountAsync());
        Assert.Equal(3, await db.RoleProfiles.CountAsync());
        Assert.All(await db.RoleProfiles.Include(r => r.Skills).ToListAsync(), r => Assert.NotEmpty(r.Skills));
    }

    [Fact]
    public async Task Six_sample_employees_with_one_manager_are_seeded()
    {
        var (scope, db) = factory.CreateDb();
        await using var _ = scope;

        var employees = await db.Employees.ToListAsync();
        var manager = await db.Employees.Include(e => e.DirectReports)
            .SingleAsync(e => e.Email == DevDataSeeder.ManagerEmail);

        Assert.Equal(6, employees.Count);
        Assert.Null(manager.ManagerId);
        Assert.Equal(5, manager.DirectReports.Count);
    }

    [Fact]
    public async Task Every_seeded_rating_has_history()
    {
        var (scope, db) = factory.CreateDb();
        await using var _ = scope;

        var ratingsWithoutHistory = await db.EmployeeSkills
            .Where(es => !db.SkillHistory.Any(h => h.EmployeeId == es.EmployeeId && h.SkillId == es.SkillId))
            .CountAsync();

        Assert.True(await db.EmployeeSkills.AnyAsync());
        Assert.Equal(0, ratingsWithoutHistory);
    }

    [Fact]
    public async Task Seeder_does_nothing_when_run_twice()
    {
        var (scope, db) = factory.CreateDb();
        await using var _ = scope;
        var seeder = new DevDataSeeder(db, TimeProvider.System);

        await seeder.SeedAsync();

        Assert.Equal(6, await db.Employees.CountAsync());
    }
}
