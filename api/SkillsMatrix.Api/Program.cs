using Microsoft.EntityFrameworkCore;
using SkillsMatrix.Api.Data;
using SkillsMatrix.Api.Features.Health;

var builder = WebApplication.CreateBuilder(args);

// Connection string comes from user-secrets locally (ConnectionStrings:SkillsMatrix),
// and from app settings / Key Vault in Azure. Never from appsettings.json.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SkillsMatrix")));

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

app.MapHealthEndpoints();

app.Run();

public partial class Program { }
