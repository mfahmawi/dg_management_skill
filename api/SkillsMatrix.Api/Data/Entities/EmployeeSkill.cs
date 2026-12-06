namespace SkillsMatrix.Api.Data.Entities;

public enum SkillStatus
{
    PendingReview,
    Confirmed,
}

/// <summary>One row per employee + skill. Levels are 0–5 (see SPEC.md level scale).</summary>
public sealed class EmployeeSkill
{
    public int EmployeeId { get; set; }
    public Employee? Employee { get; set; }
    public int SkillId { get; set; }
    public Skill? Skill { get; set; }

    public int SelfLevel { get; set; }
    public DateTimeOffset SelfRatedAt { get; set; }

    public int? ManagerLevel { get; set; }
    public DateTimeOffset? ManagerRatedAt { get; set; }
    /// <summary>The manager who set ManagerLevel.</summary>
    public int? ManagerId { get; set; }
    public Employee? Manager { get; set; }

    public SkillStatus Status { get; set; } = SkillStatus.PendingReview;
    public string? EvidenceUrl { get; set; }
    public string? Notes { get; set; }
}
