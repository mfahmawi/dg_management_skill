namespace SkillsMatrix.Api.Auth;

/// <summary>Role claim values (SPEC.md roles).</summary>
public static class AppRoles
{
    public const string Engineer = "Engineer";
    public const string Manager = "Manager";
    public const string Admin = "Admin";
}

/// <summary>Named authorization policies. Endpoints use these, never role strings.</summary>
public static class Policies
{
    /// <summary>Any signed-in active employee.</summary>
    public const string Engineer = "Engineer";
    /// <summary>Managers, and Admins (SPEC.md: Admin can do everything).</summary>
    public const string Manager = "Manager";
    public const string Admin = "Admin";
}
