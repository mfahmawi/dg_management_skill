using Microsoft.EntityFrameworkCore;
using SkillsMatrix.Api.Data.Entities;

namespace SkillsMatrix.Api.Data.Seed;

/// <summary>
/// Sample people and ratings for local development only. Never runs in production.
/// Runs once: does nothing if any employee already exists.
/// </summary>
public sealed class DevDataSeeder(AppDbContext db, TimeProvider time)
{
    public const string ManagerEmail = "omar.khalil@example.com";

    public async Task SeedAsync(CancellationToken ct = default)
    {
        if (await db.Employees.AnyAsync(ct))
        {
            return;
        }

        var now = time.GetUtcNow();

        var manager = Person("Omar Khalil", ManagerEmail, "Engineering Manager", roleProfileId: 2, manager: null);
        var rana = Person("Rana Saleh", "rana.saleh@example.com", "Senior Software Engineer", 2, manager);
        var yousef = Person("Yousef Nasser", "yousef.nasser@example.com", "Software Engineer", 1, manager);
        var dana = Person("Dana Odeh", "dana.odeh@example.com", "AI Engineer", 3, manager);
        var karim = Person("Karim Aziz", "karim.aziz@example.com", "Junior Software Engineer", 1, manager);
        var maya = Person("Maya Hamdan", "maya.hamdan@example.com", "Senior Software Engineer", 2, manager);

        db.Employees.AddRange(manager, rana, yousef, dana, karim, maya);
        await db.SaveChangesAsync(ct);

        // Confirmed by the manager 30 days ago.
        Confirmed(rana, skillId: 1, self: 4, managerLevel: 4, manager, now.AddDays(-30));
        Confirmed(rana, skillId: 8, self: 4, managerLevel: 3, manager, now.AddDays(-30));
        Confirmed(dana, skillId: 25, self: 3, managerLevel: 3, manager, now.AddDays(-20));
        // Stale: last assessed more than 180 days ago (SPEC.md rule 6).
        Confirmed(yousef, skillId: 1, self: 2, managerLevel: 2, manager, now.AddDays(-200));
        Confirmed(maya, skillId: 15, self: 3, managerLevel: 3, manager, now.AddDays(-400));

        // Waiting for the manager's review.
        Pending(dana, skillId: 26, self: 4, now.AddDays(-2));
        Pending(dana, skillId: 27, self: 2, now.AddDays(-2));
        Pending(karim, skillId: 1, self: 2, now.AddDays(-1));
        Pending(karim, skillId: 13, self: 1, now.AddDays(-1));
        Pending(yousef, skillId: 2, self: 3, now.AddDays(-5));

        await db.SaveChangesAsync(ct);
    }

    private static Employee Person(string name, string email, string title, int roleProfileId, Employee? manager)
        => new() { FullName = name, Email = email, JobTitle = title, RoleProfileId = roleProfileId, Manager = manager };

    private void Pending(Employee e, int skillId, int self, DateTimeOffset at)
    {
        db.EmployeeSkills.Add(new EmployeeSkill
        {
            EmployeeId = e.Id, SkillId = skillId, SelfLevel = self, SelfRatedAt = at,
            Status = SkillStatus.PendingReview,
        });
        History(e, skillId, null, self, e, ChangeType.Self, at);
    }

    private void Confirmed(Employee e, int skillId, int self, int managerLevel, Employee manager, DateTimeOffset at)
    {
        db.EmployeeSkills.Add(new EmployeeSkill
        {
            EmployeeId = e.Id, SkillId = skillId, SelfLevel = self, SelfRatedAt = at.AddDays(-1),
            ManagerLevel = managerLevel, ManagerRatedAt = at, ManagerId = manager.Id,
            Status = SkillStatus.Confirmed,
        });
        History(e, skillId, null, self, e, ChangeType.Self, at.AddDays(-1));
        History(e, skillId, self, managerLevel, manager, ChangeType.Manager, at);
    }

    private void History(Employee e, int skillId, int? oldLevel, int newLevel, Employee by, ChangeType type, DateTimeOffset at)
        => db.SkillHistory.Add(new SkillHistory
        {
            EmployeeId = e.Id, SkillId = skillId, OldLevel = oldLevel, NewLevel = newLevel,
            ChangedByEmployeeId = by.Id, ChangeType = type, ChangedAt = at,
        });
}
