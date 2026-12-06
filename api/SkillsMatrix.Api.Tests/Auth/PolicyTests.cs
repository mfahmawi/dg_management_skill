using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using SkillsMatrix.Api.Auth;
using SkillsMatrix.Api.Tests.Infrastructure;

namespace SkillsMatrix.Api.Tests.Auth;

/// <summary>Each named policy allows and blocks the right roles (roles themselves are tested in DevAuthTests).</summary>
[Collection(DatabaseCollection.Name)]
public sealed class PolicyTests(ApiFactory factory)
{
    [Theory]
    [InlineData(Policies.Engineer, new[] { AppRoles.Engineer }, true)]
    [InlineData(Policies.Engineer, new string[0], false)]
    [InlineData(Policies.Manager, new[] { AppRoles.Engineer }, false)]
    [InlineData(Policies.Manager, new[] { AppRoles.Engineer, AppRoles.Manager }, true)]
    [InlineData(Policies.Manager, new[] { AppRoles.Engineer, AppRoles.Admin }, true)]
    [InlineData(Policies.Admin, new[] { AppRoles.Engineer, AppRoles.Manager }, false)]
    [InlineData(Policies.Admin, new[] { AppRoles.Engineer, AppRoles.Admin }, true)]
    public async Task Policy_checks_roles(string policy, string[] roles, bool allowed)
    {
        var authorization = factory.Services.GetRequiredService<IAuthorizationService>();
        var user = new ClaimsPrincipal(new ClaimsIdentity(
            roles.Select(r => new Claim(ClaimTypes.Role, r)).Append(new Claim(ClaimTypes.NameIdentifier, "1")),
            DevAuthHandler.SchemeName));

        var result = await authorization.AuthorizeAsync(user, policy);

        Assert.Equal(allowed, result.Succeeded);
    }

    [Fact]
    public async Task Anonymous_user_fails_every_policy()
    {
        var authorization = factory.Services.GetRequiredService<IAuthorizationService>();
        var anonymous = new ClaimsPrincipal(new ClaimsIdentity());

        foreach (var policy in new[] { Policies.Engineer, Policies.Manager, Policies.Admin })
        {
            Assert.False((await authorization.AuthorizeAsync(anonymous, policy)).Succeeded);
        }
    }
}
