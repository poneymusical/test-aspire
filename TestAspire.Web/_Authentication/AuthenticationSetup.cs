using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Shared;

namespace TestAspire.Web._Authentication;

internal static class AuthenticationSetup
{
    internal static WebApplicationBuilder AddAuthentication(this WebApplicationBuilder builder)
    {
        builder.Services.AddAuthentication(options =>
            {
                options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
            })
            .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddKeycloakOpenIdConnect(
                serviceName: Constants.Services.Keycloak,
                realm: Constants.Authentication.Realm,
                options =>
                {
                    options.ClientId = Constants.Authentication.WebClient;
                    options.ResponseType = OpenIdConnectResponseType.Code;
                    options.Scope.Add(Constants.Authentication.ApiScope);
                    options.RequireHttpsMetadata = !builder.Environment.IsDevelopment();
                    options.MapInboundClaims = false;
                    options.TokenValidationParameters.NameClaimType = "name";
                    options.TokenValidationParameters.RoleClaimType = "roles";
                    options.SaveTokens = true;
                    options.Events = new OpenIdConnectEvents
                    {
                        OnRedirectToIdentityProviderForSignOut = context =>
                        {
                            var idToken = context.HttpContext.User.FindFirst("id_token")?.Value;
                            if (!string.IsNullOrEmpty(idToken))
                            {
                                context.ProtocolMessage.IdTokenHint = idToken;
                            }
                            return Task.CompletedTask;
                        }
                    };
                });
        
        return builder;
    }

    internal static WebApplication MapSignout(this WebApplication app)
    {
        app.MapGet("signout", async context =>
        {
            await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            await context.SignOutAsync(OpenIdConnectDefaults.AuthenticationScheme);
        });
        return app;
    }
}