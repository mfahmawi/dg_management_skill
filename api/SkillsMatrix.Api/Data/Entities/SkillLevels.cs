namespace SkillsMatrix.Api.Data.Entities;

/// <summary>Fixed level scale from SPEC.md: 0 None … 5 Expert.</summary>
public static class SkillLevels
{
    public const int Min = 0;
    public const int Max = 5;
    /// <summary>A role target of 0 means "not expected", so targets start at 1.</summary>
    public const int MinTarget = 1;
}
