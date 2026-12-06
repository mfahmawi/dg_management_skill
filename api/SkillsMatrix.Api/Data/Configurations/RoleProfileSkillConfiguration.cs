using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillsMatrix.Api.Data.Entities;
using SkillsMatrix.Api.Data.Seed;

namespace SkillsMatrix.Api.Data.Configurations;

internal sealed class RoleProfileSkillConfiguration : IEntityTypeConfiguration<RoleProfileSkill>
{
    public void Configure(EntityTypeBuilder<RoleProfileSkill> b)
    {
        b.HasKey(rs => new { rs.RoleProfileId, rs.SkillId });

        b.HasOne(rs => rs.RoleProfile)
            .WithMany(r => r.Skills)
            .HasForeignKey(rs => rs.RoleProfileId)
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(rs => rs.Skill)
            .WithMany()
            .HasForeignKey(rs => rs.SkillId)
            .OnDelete(DeleteBehavior.Restrict);

        b.ToTable(t => t.HasCheckConstraint("CK_RoleProfileSkills_TargetLevel", $"[TargetLevel] BETWEEN {SkillLevels.MinTarget} AND {SkillLevels.Max}"));

        b.HasData(CatalogSeed.RoleProfileSkills);
    }
}
