using Shared;
using TestAspire.Api.MigrationService;
using TestAspire.Api.Persistence;

var builder = Host.CreateApplicationBuilder(args);
builder.AddServiceDefaults();
builder.Services.AddHostedService<Worker>();
builder.Services.AddOpenTelemetry()
    .WithTracing(tracing => tracing.AddSource(Worker.ActivitySourceName));

builder.AddNpgsqlDbContext<AppDbContext>(Constants.Databases.Api);

var host = builder.Build();
host.Run();