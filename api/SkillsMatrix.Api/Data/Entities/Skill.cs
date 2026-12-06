namespace SkillsMatrix.Api.Data.Entities;

public sealed class Skill
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public SkillCategory? Category { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
}
