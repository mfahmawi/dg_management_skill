using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillsMatrix.Api.Data.Entities;

namespace SkillsMatrix.Api.Data.Configurations;

internal sealed class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> b)
    {
        b.Property(e => e.FullName).HasMaxLength(200);
        b.Property(e => e.Email).HasMaxLength(256);
        b.Property(e => e.JobTitle).HasMaxLength(200);
        b.Property(e => e.ExternalHrId).HasMaxLength(100);
        b.Property(e => e.IsActive).HasDefaultValue(true);

        b.HasIndex(e => e.Email).IsUnique();
        // Unique only when set: many employees can have no HR id yet.
        b.HasIndex(e => e.ExternalHrId).IsUnique().HasFilter("[ExternalHrId] IS NOT NULL");

        b.HasOne(e => e.Manager)
            .WithMany(e => e.DirectReports)
            .HasForeignKey(e => e.ManagerId)
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(e => e.RoleProfile)
            .WithMany()
            .HasForeignKey(e => e.RoleProfileId)
            .OnDelete(DeleteBehavior.Restrict);

        b.ToTable(t => t.HasCheckConstraint("CK_Employees_NotOwnManager", "[ManagerId] IS NULL OR [ManagerId] <> [Id]"));
    }
}
