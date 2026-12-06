using Microsoft.EntityFrameworkCore;

namespace SkillsMatrix.Api.Data;

// Entities, configurations and seed arrive in slice 1 (Data model).
public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
}
