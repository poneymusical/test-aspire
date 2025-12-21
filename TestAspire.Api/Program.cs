using Microsoft.OpenApi;
using Shared;
using TestAspire.Api._Authentication;
using TestAspire.Api.Departments;
using TestAspire.Api.Persistence;
using TestAspire.Api.Persons;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddAuthentication();
builder.Services.AddAuthorization();

builder.Services.AddProblemDetails();
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes = new Dictionary<string, IOpenApiSecurityScheme>
        {
            ["OAuth2"] = new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.OAuth2,
                Flows = new OpenApiOAuthFlows
                {
                    AuthorizationCode = new OpenApiOAuthFlow
                    {
                        AuthorizationUrl = new Uri($"https://{Constants.Services.Keycloak}/auth/realms/{Constants.Authentication.Realm}/protocol/openid-connect/auth"),
                        TokenUrl = new Uri($"https://{Constants.Services.Keycloak}/auth/realms/{Constants.Authentication.Realm}/protocol/openid-connect/token"),
                        Scopes = new Dictionary<string, string>
                        {
                            ["api"] = "API Access"
                        }
                    }
                }
            }
        };
        document.Security =
        [
            new OpenApiSecurityRequirement
            {
                { new OpenApiSecuritySchemeReference("OAuth2"), ["api"] }
            }
        ];
        
        return Task.CompletedTask;
    });
});
builder.Services.AddValidation();
builder.AddNpgsqlDbContext<AppDbContext>(Constants.Databases.Api);

var app = builder.Build();
app.UseExceptionHandler();
app.UseAuthentication();
app.UseAuthorization();

app.MapOpenApi().AllowAnonymous();
app.MapDefaultEndpoints();
app.MapPersonsEndpoints();
app.MapDepartmentsEndpoints();

app.Run();