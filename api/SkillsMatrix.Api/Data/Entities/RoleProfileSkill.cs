namespace SkillsMatrix.Api.Data.Entities;

/// <summary>Target level (1–5) a role profile expects for a skill.</summary>
public sealed class RoleProfileSkill
{
    public int RoleProfileId { get; set; }
    public RoleProfile? RoleProfile { get; set; }
    public int SkillId { get; set; }
    public Skill? Skill { get; set; }
    public int TargetLevel { get; set; }
}
