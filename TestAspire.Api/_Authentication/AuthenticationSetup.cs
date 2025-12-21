using Shared;

namespace TestAspire.Api._Authentication;

internal static class AuthenticationSetup
{
    internal static WebApplicationBuilder AddAuthentication(this WebApplicationBuilder builder)
    {
        builder.Services.AddAuthentication()
            .AddKeycloakJwtBearer(
                serviceName: Constants.Services.Keycloak,
                realm: Constants.Authentication.Realm,
                options =>
                {
                    options.Audience = Constants.Authentication.ApiScope;
                    options.RequireHttpsMetadata = !builder.Environment.IsDevelopment();
                });
        return builder;
    }
}