namespace SkillsMatrix.Api.Features.Health;

public sealed record HealthResponse(string Status);

public static class HealthEndpoints
{
    // Liveness only: does not touch the database, so it runs anywhere (including Linux CI).
    public static IEndpointRouteBuilder MapHealthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/health").WithTags("Health");

        group.MapGet("/", () => TypedResults.Ok(new HealthResponse("ok")))
            .WithName("GetHealth")
            .AllowAnonymous();

        return app;
    }
}
