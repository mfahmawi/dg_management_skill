namespace SkillsMatrix.Api.Data.Entities;

public sealed class RoleProfile
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public List<RoleProfileSkill> Skills { get; set; } = [];
}
