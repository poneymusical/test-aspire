using Microsoft.Extensions.Hosting;
using Scalar.Aspire;
using Shared;

var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres(Constants.Services.Postgres)
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent);

var apiDatabase = postgres.AddDatabase(Constants.Databases.Api);

var apiMigrationService =
    builder.AddProject<Projects.TestAspire_Api_MigrationService>(Constants.Services.ApiMigrationService)
        .WithReference(apiDatabase).WaitFor(apiDatabase);

var apiService = builder.AddProject<Projects.TestAspire_Api>(Constants.Services.Api)
    .WithHttpHealthCheck(Constants.Endpoints.Health)
    .WithReference(apiDatabase).WaitFor(apiDatabase)
    .WithReference(apiMigrationService).WaitForCompletion(apiMigrationService);

var scalar = builder.AddScalarApiReference(options =>
    {
        if (builder.Environment.IsDevelopment())
            options.AllowSelfSignedCertificates();
        options.PreferHttpsEndpoint();
    })
    .WithApiReference(apiService).WaitFor(apiService);

var frontend = builder.AddProject<Projects.TestAspire_Web>(Constants.Services.Frontend)
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck(Constants.Endpoints.Health)
    .WithReference(apiService).WaitFor(apiService);

builder.Build().Run();
