using Microsoft.Extensions.Hosting;
using Scalar.Aspire;
using Shared;

var builder = DistributedApplication.CreateBuilder(args);

var keycloak = builder.AddKeycloak(Constants.Services.Keycloak, Constants.Ports.Keycloak)
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent);

var postgres = builder.AddPostgres(Constants.Services.Postgres)
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent);

var apiDatabase = postgres.AddDatabase(Constants.Databases.Api);

var apiMigrationService =
    builder.AddProject<Projects.TestAspire_Api_MigrationService>(Constants.Services.ApiMigration)
        .WithReference(apiDatabase).WaitFor(apiDatabase);

var apiService = builder.AddProject<Projects.TestAspire_Api>(Constants.Services.Api)
    .WithHttpHealthCheck(Constants.Endpoints.Health)
    .WithReference(apiDatabase).WaitFor(apiDatabase)
    .WithReference(apiMigrationService).WaitForCompletion(apiMigrationService)
    .WithReference(keycloak).WaitFor(keycloak);

// var scalar = builder.AddScalarApiReference(Constants.Services.Scalar, Constants.Ports.Scalar, options =>
//     {
//         if (builder.Environment.IsDevelopment())
//             options.AllowSelfSignedCertificates();
//         options.PreferHttpsEndpoint();
//         options.WithTheme(ScalarTheme.Purple);
//         options.AddPreferredSecuritySchemes("OAuth2")
//             .AddAuthorizationCodeFlow("OAuth2", flow =>
//             {
//                 flow.WithClientId(Constants.Authentication.ScalarClient);
//                 flow.WithAuthorizationUrl($"https+http://{Constants.Services.Keycloak}/auth/realms/{Constants.Authentication.Realm}/protocol/openid-connect/auth");
//                 flow.WithTokenUrl($"https+http://{Constants.Services.Keycloak}/auth/realms/{Constants.Authentication.Realm}/protocol/openid-connect/token");
//                 flow.WithSelectedScopes("api");
//             });
//     })
//     .WithApiReference(apiService).WaitFor(apiService);

var frontend = builder.AddProject<Projects.TestAspire_Web>(Constants.Services.Frontend)
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck(Constants.Endpoints.Health)
    .WithReference(apiService).WaitFor(apiService)
    .WithReference(keycloak).WaitFor(keycloak);

builder.Build().Run();
