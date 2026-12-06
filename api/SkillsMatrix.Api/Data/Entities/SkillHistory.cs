namespace SkillsMatrix.Api.Data.Entities;

public enum ChangeType
{
    Self,
    Manager,
}

/// <summary>Append-only. AppDbContext refuses updates and deletes of these rows.</summary>
public sealed class SkillHistory
{
    public long Id { get; set; }
    public int EmployeeId { get; set; }
    public Employee? Employee { get; set; }
    public int SkillId { get; set; }
    public Skill? Skill { get; set; }
    public int? OldLevel { get; set; }
    public int NewLevel { get; set; }
    public int ChangedByEmployeeId { get; set; }
    public Employee? ChangedBy { get; set; }
    public ChangeType ChangeType { get; set; }
    public DateTimeOffset ChangedAt { get; set; }
}
