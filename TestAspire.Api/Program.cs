using Shared;
using TestAspire.Api._Authentication;
using TestAspire.Api.Departments;
using TestAspire.Api.Persistence;
using TestAspire.Api.Persons;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddAuthentication();
builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build());

builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
builder.Services.AddValidation();
builder.AddNpgsqlDbContext<AppDbContext>(Constants.Databases.Api);

var app = builder.Build();
app.UseExceptionHandler();
app.UseAuthentication();
app.UseAuthorization();
app.MapOpenApi().AllowAnonymous();
app.MapPersonsEndpoints();
app.MapDepartmentsEndpoints();
app.MapDefaultEndpoints();
app.Run();