using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using SkillsMatrix.Api.Auth;
using SkillsMatrix.Api.Data.Entities;
using SkillsMatrix.Api.Features.DevAuth;
using SkillsMatrix.Api.Features.Me;
using SkillsMatrix.Api.Tests.Infrastructure;

namespace SkillsMatrix.Api.Tests.Auth;

[Collection(DatabaseCollection.Name)]
public sealed class DevAuthTests(ApiFactory factory)
{
    [Fact]
    public async Task Me_without_login_is_401()
    {
        var response = await factory.CreateClient().GetAsync("/api/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("999999")]
    [InlineData("not-a-number")]
    public async Task Me_with_unknown_user_is_401(string header)
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add(DevAuthHandler.HeaderName, header);

        var response = await client.GetAsync("/api/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Me_with_inactive_user_is_401()
    {
        var (scope, db) = factory.CreateDb();
        await using var _ = scope;
        var inactive = new Employee { FullName = "Gone", Email = "gone@example.com", JobTitle = "X", IsActive = false };
        db.Employees.Add(inactive);
        await db.SaveChangesAsync();
        try
        {
            var client = factory.CreateClient();
            client.DefaultRequestHeaders.Add(DevAuthHandler.HeaderName, inactive.Id.ToString());

            var response = await client.GetAsync("/api/me");

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
        finally
        {
            db.Employees.Remove(inactive);
            await db.SaveChangesAsync();
        }
    }

    [Theory]
    [InlineData(SeedPeople.Engineer, new[] { AppRoles.Engineer })]
    [InlineData(SeedPeople.Manager, new[] { AppRoles.Engineer, AppRoles.Manager })]
    [InlineData(SeedPeople.Admin, new[] { AppRoles.Engineer, AppRoles.Admin })]
    public async Task Me_returns_the_user_and_roles(string email, string[] expectedRoles)
    {
        var client = await factory.CreateClientAsAsync(email);

        var me = await client.GetFromJsonAsync<MeResponse>("/api/me");

        Assert.NotNull(me);
        Assert.Equal(email, me.Email);
        Assert.Equal(expectedRoles.Order(), me.Roles.Order());
    }

    [Fact]
    public async Task Dev_user_list_is_open_and_lists_active_seeded_people()
    {
        var users = await factory.CreateClient().GetFromJsonAsync<List<DevUserResponse>>("/api/dev-auth/users");

        Assert.NotNull(users);
        Assert.Equal(6, users.Count);
        Assert.Single(users, u => u.Roles.Contains(AppRoles.Admin));
        Assert.Single(users, u => u.Roles.Contains(AppRoles.Manager));
    }

    [Fact]
    public async Task Outside_development_dev_login_is_off()
    {
        using var production = factory.WithWebHostBuilder(b => b.UseEnvironment("Production"));
        var client = production.CreateClient();
        client.DefaultRequestHeaders.Add(DevAuthHandler.HeaderName, "1");

        // Not mapped; the fallback policy answers 401 for unknown routes too, so nothing leaks.
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/dev-auth/users")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/me")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/health")).StatusCode);
    }

    [Fact]
    public void Enabling_dev_login_outside_development_stops_startup()
    {
        using var production = factory.WithWebHostBuilder(b => b
            .UseEnvironment("Production")
            .UseSetting("DevAuth:Enabled", "true"));

        var error = Assert.Throws<InvalidOperationException>(() => production.CreateClient());
        Assert.Contains("DevAuth:Enabled", error.Message);
    }
}
