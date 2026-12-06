using System.Security.Claims;
using SkillsMatrix.Api.Auth;

namespace SkillsMatrix.Api.Features.Me;

public sealed record MeResponse(int EmployeeId, string FullName, string Email, IReadOnlyList<string> Roles);

public static class MeEndpoints
{
    public static IEndpointRouteBuilder MapMeEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/me").WithTags("Me").RequireAuthorization(Policies.Engineer);

        group.MapGet("/", (ClaimsPrincipal user) => TypedResults.Ok(new MeResponse(
                int.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!),
                user.FindFirstValue(ClaimTypes.Name)!,
                user.FindFirstValue(ClaimTypes.Email)!,
                user.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList())))
            .WithName("GetMe");

        return app;
    }
}
