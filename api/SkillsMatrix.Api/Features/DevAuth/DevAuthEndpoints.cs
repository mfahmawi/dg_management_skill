using SkillsMatrix.Api.Auth;

namespace SkillsMatrix.Api.Features.DevAuth;

public sealed record DevUserResponse(int Id, string FullName, string JobTitle, IReadOnlyList<string> Roles);

public static class DevAuthEndpoints
{
    /// <summary>Lists the people the dev login can act as. Mapped only when DevAuth is enabled (Development).</summary>
    public static IEndpointRouteBuilder MapDevAuthEndpoints(this IEndpointRouteBuilder app, IConfiguration config)
    {
        if (!config.IsDevAuthEnabled())
        {
            return app;
        }

        var group = app.MapGroup("/api/dev-auth").WithTags("DevAuth").AllowAnonymous();

        group.MapGet("/users", async (DevUserDirectory users, CancellationToken ct) =>
            {
                var list = await users.ListActiveAsync(ct);
                return TypedResults.Ok(list.Select(u => new DevUserResponse(u.Id, u.FullName, u.JobTitle, u.Roles)).ToList());
            })
            .WithName("GetDevUsers");

        return app;
    }
}
