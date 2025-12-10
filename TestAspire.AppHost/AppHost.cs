using Shared;

var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres(Constants.Services.Postgres)
    .WithDataVolume();

var apiDatabase = postgres.AddDatabase(Constants.Databases.Api);

var apiService = builder.AddProject<Projects.TestAspire_ApiService>(Constants.Services.Api)
    .WithHttpHealthCheck(Constants.Endpoints.Health)
    .WithReference(apiDatabase)
    .WaitFor(apiDatabase);

var frontend = builder.AddProject<Projects.TestAspire_Web>(Constants.Services.Frontend)
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck(Constants.Endpoints.Health)
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();
