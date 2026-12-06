namespace SkillsMatrix.Api.Data.Entities;

public sealed class Employee
{
    public int Id { get; set; }
    public required string FullName { get; set; }
    public required string Email { get; set; }
    public required string JobTitle { get; set; }
    public int? RoleProfileId { get; set; }
    public RoleProfile? RoleProfile { get; set; }
    public int? ManagerId { get; set; }
    public Employee? Manager { get; set; }
    public List<Employee> DirectReports { get; set; } = [];
    public bool IsActive { get; set; } = true;
    public string? ExternalHrId { get; set; }
    public List<EmployeeSkill> Skills { get; set; } = [];
}
