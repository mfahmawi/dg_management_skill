using Microsoft.AspNetCore.Authorization;

namespace SkillsMatrix.Api.Auth;

public static class AuthSetup
{
    public static bool IsDevAuthEnabled(this IConfiguration config)
        => config.GetSection(DevAuthOptions.Section).GetValue<bool>(nameof(DevAuthOptions.Enabled));

    public static WebApplicationBuilder AddAppAuth(this WebApplicationBuilder builder)
    {
        var devAuth = builder.Configuration.IsDevAuthEnabled();
        if (devAuth && !builder.Environment.IsDevelopment())
        {
            // Fake login lets anyone act as anyone. Refuse to start rather than expose it.
            throw new InvalidOperationException("DevAuth:Enabled is only allowed in the Development environment.");
        }

        if (devAuth)
        {
            builder.Services.Configure<DevAuthOptions>(builder.Configuration.GetSection(DevAuthOptions.Section));
            builder.Services.AddScoped<DevUserDirectory>();
            builder.Services.AddAuthentication(DevAuthHandler.SchemeName)
                .AddScheme<Microsoft.AspNetCore.Authentication.AuthenticationSchemeOptions, DevAuthHandler>(DevAuthHandler.SchemeName, null);
        }
        else
        {
            builder.Services.AddAuthentication(NoLoginHandler.SchemeName)
                .AddScheme<Microsoft.AspNetCore.Authentication.AuthenticationSchemeOptions, NoLoginHandler>(NoLoginHandler.SchemeName, null);
        }

        builder.Services.AddAuthorizationBuilder()
            .AddPolicy(Policies.Engineer, p => p.RequireAuthenticatedUser().RequireRole(AppRoles.Engineer, AppRoles.Manager, AppRoles.Admin))
            .AddPolicy(Policies.Manager, p => p.RequireAuthenticatedUser().RequireRole(AppRoles.Manager, AppRoles.Admin))
            .AddPolicy(Policies.Admin, p => p.RequireAuthenticatedUser().RequireRole(AppRoles.Admin))
            // Safe default: an endpoint without its own policy still needs a signed-in employee.
            .SetFallbackPolicy(new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .RequireRole(AppRoles.Engineer, AppRoles.Manager, AppRoles.Admin)
                .Build());

        return builder;
    }
}
