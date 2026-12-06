using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SkillsMatrix.Api.Data;
using Entities = SkillsMatrix.Api.Data.Entities;

namespace SkillsMatrix.Api.Auth;

public sealed record DevUser(int Id, string FullName, string Email, string JobTitle, IReadOnlyList<string> Roles);

/// <summary>
/// The one place that decides a dev user's roles:
/// Engineer = every active employee; Manager = has an active direct report;
/// Admin = email listed in DevAuth:AdminEmails.
/// </summary>
public sealed class DevUserDirectory(AppDbContext db, IOptions<DevAuthOptions> options)
{
    public async Task<IReadOnlyList<DevUser>> ListActiveAsync(CancellationToken ct)
    {
        var rows = await Query(db.Employees.OrderBy(e => e.FullName)).ToListAsync(ct);
        return rows.Select(ToDevUser).ToList();
    }

    public async Task<DevUser?> FindActiveAsync(int id, CancellationToken ct)
    {
        var row = await Query(db.Employees.Where(e => e.Id == id)).SingleOrDefaultAsync(ct);
        return row is null ? null : ToDevUser(row);
    }

    private static IQueryable<Row> Query(IQueryable<Entities.Employee> employees) => employees
        .AsNoTracking()
        .Where(e => e.IsActive)
        .Select(e => new Row(e.Id, e.FullName, e.Email, e.JobTitle, e.DirectReports.Any(r => r.IsActive)));

    private DevUser ToDevUser(Row row)
    {
        List<string> roles = [AppRoles.Engineer];
        if (row.HasActiveReports)
        {
            roles.Add(AppRoles.Manager);
        }
        if (options.Value.AdminEmails.Contains(row.Email, StringComparer.OrdinalIgnoreCase))
        {
            roles.Add(AppRoles.Admin);
        }
        return new DevUser(row.Id, row.FullName, row.Email, row.JobTitle, roles);
    }

    private sealed record Row(int Id, string FullName, string Email, string JobTitle, bool HasActiveReports);
}
