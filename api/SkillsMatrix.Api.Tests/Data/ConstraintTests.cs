using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SkillsMatrix.Api.Data;
using SkillsMatrix.Api.Data.Entities;
using SkillsMatrix.Api.Data.Seed;
using SkillsMatrix.Api.Tests.Infrastructure;

namespace SkillsMatrix.Api.Tests.Data;

/// <summary>
/// Database rules from SPEC.md, checked against real SQL Server.
/// Tests that would save data run in a transaction that is rolled back, so the shared seed stays as is.
/// </summary>
[Collection(DatabaseCollection.Name)]
public sealed class ConstraintTests(ApiFactory factory)
{
    [Fact]
    public async Task Employee_email_must_be_unique()
    {
        await InRolledBackTransaction(async db =>
        {
            db.Employees.Add(new Employee { FullName = "Copy", Email = DevDataSeeder.ManagerEmail, JobTitle = "X" });

            await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        });
    }

    [Fact]
    public async Task External_hr_id_is_unique_only_when_set()
    {
        await InRolledBackTransaction(async db =>
        {
            db.Employees.Add(new Employee { FullName = "A", Email = "a@example.com", JobTitle = "X" });
            db.Employees.Add(new Employee { FullName = "B", Email = "b@example.com", JobTitle = "X" });
            await db.SaveChangesAsync(); // two NULL HR ids are fine

            db.Employees.Add(new Employee { FullName = "C", Email = "c@example.com", JobTitle = "X", ExternalHrId = "HR-1" });
            db.Employees.Add(new Employee { FullName = "D", Email = "d@example.com", JobTitle = "X", ExternalHrId = "HR-1" });
            await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        });
    }

    [Fact]
    public async Task Skill_name_is_unique_within_a_category_only()
    {
        await InRolledBackTransaction(async db =>
        {
            db.Skills.Add(new Skill { CategoryId = 2, Name = "C#" }); // "C#" exists in category 1
            await db.SaveChangesAsync();

            db.Skills.Add(new Skill { CategoryId = 1, Name = "C#" });
            await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        });
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(6)]
    public async Task Self_level_outside_0_to_5_is_rejected(int level)
    {
        await InRolledBackTransaction(async db =>
        {
            var employeeId = await db.Employees.Where(e => e.Email == DevDataSeeder.ManagerEmail).Select(e => e.Id).SingleAsync();
            db.EmployeeSkills.Add(new EmployeeSkill { EmployeeId = employeeId, SkillId = 30, SelfLevel = level, SelfRatedAt = DateTimeOffset.UtcNow });

            await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        });
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public async Task Role_target_level_outside_1_to_5_is_rejected(int target)
    {
        await InRolledBackTransaction(async db =>
        {
            db.RoleProfileSkills.Add(new RoleProfileSkill { RoleProfileId = 1, SkillId = 30, TargetLevel = target });

            await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        });
    }

    [Fact]
    public async Task Nobody_reviews_their_own_skill()
    {
        await InRolledBackTransaction(async db =>
        {
            var employeeId = await db.Employees.Where(e => e.Email == DevDataSeeder.ManagerEmail).Select(e => e.Id).SingleAsync();
            db.EmployeeSkills.Add(new EmployeeSkill
            {
                EmployeeId = employeeId, SkillId = 30, SelfLevel = 3, SelfRatedAt = DateTimeOffset.UtcNow,
                ManagerLevel = 3, ManagerRatedAt = DateTimeOffset.UtcNow, ManagerId = employeeId, Status = SkillStatus.Confirmed,
            });

            await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        });
    }

    [Fact]
    public async Task Deleting_a_category_that_has_skills_is_blocked()
    {
        await InRolledBackTransaction(async db =>
        {
            db.SkillCategories.Remove(await db.SkillCategories.SingleAsync(c => c.Id == 1));

            await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        });
    }

    [Fact]
    public async Task Skill_history_can_be_appended()
    {
        await InRolledBackTransaction(async db =>
        {
            var employeeId = await db.Employees.Where(e => e.Email == DevDataSeeder.ManagerEmail).Select(e => e.Id).SingleAsync();
            db.SkillHistory.Add(new SkillHistory
            {
                EmployeeId = employeeId, SkillId = 30, NewLevel = 2, ChangedByEmployeeId = employeeId,
                ChangeType = ChangeType.Self, ChangedAt = DateTimeOffset.UtcNow,
            });

            Assert.Equal(1, await db.SaveChangesAsync());
        });
    }

    [Fact]
    public async Task Skill_history_update_through_ef_is_refused()
    {
        var (scope, db) = factory.CreateDb();
        await using var _ = scope;
        var row = await db.SkillHistory.FirstAsync();

        row.NewLevel = row.NewLevel == 5 ? 4 : 5;

        await Assert.ThrowsAsync<InvalidOperationException>(() => db.SaveChangesAsync());
    }

    [Fact]
    public async Task Skill_history_delete_through_ef_is_refused()
    {
        var (scope, db) = factory.CreateDb();
        await using var _ = scope;

        db.SkillHistory.Remove(await db.SkillHistory.FirstAsync());

        await Assert.ThrowsAsync<InvalidOperationException>(() => db.SaveChangesAsync());
    }

    [Fact]
    public async Task Skill_history_update_and_delete_in_sql_are_blocked_by_the_database()
    {
        var (scope, db) = factory.CreateDb();
        await using var _ = scope;
        var before = await db.SkillHistory.CountAsync();

        await Assert.ThrowsAsync<SqlException>(() => db.SkillHistory.ExecuteUpdateAsync(s => s.SetProperty(h => h.NewLevel, 0)));
        await Assert.ThrowsAsync<SqlException>(() => db.SkillHistory.ExecuteDeleteAsync());

        Assert.Equal(before, await db.SkillHistory.CountAsync());
    }

    private async Task InRolledBackTransaction(Func<AppDbContext, Task> test)
    {
        var (scope, db) = factory.CreateDb();
        await using var _ = scope;
        await using var tx = await db.Database.BeginTransactionAsync();
        await test(db);
        // No commit: disposing the transaction rolls it back.
    }
}
