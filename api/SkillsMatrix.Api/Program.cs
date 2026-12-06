using Microsoft.EntityFrameworkCore;
using SkillsMatrix.Api.Auth;
using SkillsMatrix.Api.Data;
using SkillsMatrix.Api.Data.Seed;
using SkillsMatrix.Api.Features.DevAuth;
using SkillsMatrix.Api.Features.Health;
using SkillsMatrix.Api.Features.Me;

var builder = WebApplication.CreateBuilder(args);

// Connection string comes from user-secrets locally (ConnectionStrings:SkillsMatrix),
// and from app settings / Key Vault in Azure. Never from appsettings.json.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SkillsMatrix")));

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<DevDataSeeder>();
builder.Services.AddProblemDetails();
builder.AddAppAuth();

var app = builder.Build();

await app.MigrateAndSeedForDevelopmentAsync();

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseAuthentication();
app.UseAuthorization();

app.MapHealthEndpoints();
app.MapDevAuthEndpoints(app.Configuration);
app.MapMeEndpoints();

await app.RunAsync();

public partial class Program { }
