using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace SkillsMatrix.Api.Auth;

public sealed class DevAuthOptions
{
    public const string Section = "DevAuth";

    /// <summary>Turns fake login on. Allowed only in Development (checked at startup).</summary>
    public bool Enabled { get; set; }

    public string[] AdminEmails { get; set; } = [];
}

/// <summary>
/// Development-only fake login: the caller names a seeded employee in the X-Dev-User header
/// (employee id). The employee must exist and be active. Replaced by Entra ID in slice 9.
/// </summary>
public sealed class DevAuthHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    DevUserDirectory users)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    public const string SchemeName = "DevAuth";
    public const string HeaderName = "X-Dev-User";

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue(HeaderName, out var values))
        {
            return AuthenticateResult.NoResult();
        }

        if (!int.TryParse(values.ToString(), out var employeeId))
        {
            return AuthenticateResult.Fail($"{HeaderName} must be an employee id.");
        }

        var user = await users.FindActiveAsync(employeeId, Context.RequestAborted);
        if (user is null)
        {
            return AuthenticateResult.Fail("Unknown or inactive employee.");
        }

        List<Claim> claims =
        [
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Email, user.Email),
            .. user.Roles.Select(r => new Claim(ClaimTypes.Role, r)),
        ];
        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, SchemeName));
        return AuthenticateResult.Success(new AuthenticationTicket(principal, SchemeName));
    }
}

/// <summary>Used when no login is configured (outside Development until slice 9): everyone is anonymous, so protected endpoints return 401.</summary>
public sealed class NoLoginHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    public const string SchemeName = "NoLogin";

    protected override Task<AuthenticateResult> HandleAuthenticateAsync() => Task.FromResult(AuthenticateResult.NoResult());
}
