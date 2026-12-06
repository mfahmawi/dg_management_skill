using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillsMatrix.Api.Data.Entities;
using SkillsMatrix.Api.Data.Seed;

namespace SkillsMatrix.Api.Data.Configurations;

internal sealed class SkillConfiguration : IEntityTypeConfiguration<Skill>
{
    public void Configure(EntityTypeBuilder<Skill> b)
    {
        b.Property(s => s.Name).HasMaxLength(100);
        b.Property(s => s.Description).HasMaxLength(500);
        b.Property(s => s.IsActive).HasDefaultValue(true);

        b.HasIndex(s => new { s.CategoryId, s.Name }).IsUnique();

        b.HasOne(s => s.Category)
            .WithMany(c => c.Skills)
            .HasForeignKey(s => s.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        b.HasData(CatalogSeed.Skills);
    }
}
