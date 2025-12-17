using Shared;
using TestAspire.Api.Departments;
using TestAspire.Api.Persistence;
using TestAspire.Api.Persons;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
builder.Services.AddValidation();
builder.AddNpgsqlDbContext<AppDbContext>(Constants.Databases.Api);

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();
app.MapOpenApi();
app.MapPersonsEndpoints();
app.MapDepartmentsEndpoints();
app.MapDefaultEndpoints();
app.Run();