using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillsMatrix.Api.Data.Entities;
using SkillsMatrix.Api.Data.Seed;

namespace SkillsMatrix.Api.Data.Configurations;

internal sealed class RoleProfileConfiguration : IEntityTypeConfiguration<RoleProfile>
{
    public void Configure(EntityTypeBuilder<RoleProfile> b)
    {
        b.Property(r => r.Name).HasMaxLength(100);
        b.HasIndex(r => r.Name).IsUnique();

        b.HasData(CatalogSeed.RoleProfiles);
    }
}
