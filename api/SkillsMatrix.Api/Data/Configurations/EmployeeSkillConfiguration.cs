using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillsMatrix.Api.Data.Entities;

namespace SkillsMatrix.Api.Data.Configurations;

internal sealed class EmployeeSkillConfiguration : IEntityTypeConfiguration<EmployeeSkill>
{
    public void Configure(EntityTypeBuilder<EmployeeSkill> b)
    {
        b.HasKey(es => new { es.EmployeeId, es.SkillId });

        b.Property(es => es.Status).HasConversion<string>().HasMaxLength(20);
        b.Property(es => es.EvidenceUrl).HasMaxLength(2000);
        b.Property(es => es.Notes).HasMaxLength(1000);

        b.HasOne(es => es.Employee)
            .WithMany(e => e.Skills)
            .HasForeignKey(es => es.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(es => es.Skill)
            .WithMany()
            .HasForeignKey(es => es.SkillId)
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(es => es.Manager)
            .WithMany()
            .HasForeignKey(es => es.ManagerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Used by the matrix and the review queue (later slices).
        b.HasIndex(es => es.SkillId);
        b.HasIndex(es => es.Status);

        b.ToTable(t =>
        {
            t.HasCheckConstraint("CK_EmployeeSkills_SelfLevel", $"[SelfLevel] BETWEEN {SkillLevels.Min} AND {SkillLevels.Max}");
            t.HasCheckConstraint("CK_EmployeeSkills_ManagerLevel", $"[ManagerLevel] IS NULL OR [ManagerLevel] BETWEEN {SkillLevels.Min} AND {SkillLevels.Max}");
            // Rule 4: nobody reviews their own skills.
            t.HasCheckConstraint("CK_EmployeeSkills_NotSelfReviewed", "[ManagerId] IS NULL OR [ManagerId] <> [EmployeeId]");
        });
    }
}
