using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillsMatrix.Api.Data.Entities;

namespace SkillsMatrix.Api.Data.Configurations;

public sealed class SkillHistoryConfiguration : IEntityTypeConfiguration<SkillHistory>
{
    public const string AppendOnlyTriggerName = "TR_SkillHistory_AppendOnly";

    public void Configure(EntityTypeBuilder<SkillHistory> b)
    {
        b.Property(h => h.ChangeType).HasConversion<string>().HasMaxLength(20);

        b.HasOne(h => h.Employee).WithMany().HasForeignKey(h => h.EmployeeId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(h => h.Skill).WithMany().HasForeignKey(h => h.SkillId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(h => h.ChangedBy).WithMany().HasForeignKey(h => h.ChangedByEmployeeId).OnDelete(DeleteBehavior.Restrict);

        // History timeline per employee, newest first.
        b.HasIndex(h => new { h.EmployeeId, h.ChangedAt });

        b.ToTable(t =>
        {
            // Database backstop for append-only history (created in the InitialCreate migration).
            // Declared so EF Core does not use OUTPUT clauses that SQL Server blocks on tables with triggers.
            t.HasTrigger(AppendOnlyTriggerName);
            t.HasCheckConstraint("CK_SkillHistory_OldLevel", $"[OldLevel] IS NULL OR [OldLevel] BETWEEN {SkillLevels.Min} AND {SkillLevels.Max}");
            t.HasCheckConstraint("CK_SkillHistory_NewLevel", $"[NewLevel] BETWEEN {SkillLevels.Min} AND {SkillLevels.Max}");
        });
    }
}
