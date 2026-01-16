using Microsoft.IdentityModel.Logging;
using Shared;
using TestAspire.Web._Authentication;
using TestAspire.Web.ApiClients;
using TestAspire.Web.Components;

IdentityModelEventSource.ShowPII = true;

var builder = WebApplication.CreateBuilder(args);

// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();
builder.AddAuthentication();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddTelerikBlazor();
builder.Services.AddOutputCache();
builder.Services.AddBlazorBootstrap();

var apiBaseAddress = new Uri($"https+http://{Constants.Services.Api}");
builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<AuthorizationHeaderHandler>();
builder.Services.AddHttpClient<PersonsClient>(client => client.BaseAddress = apiBaseAddress).AddHttpMessageHandler<AuthorizationHeaderHandler>();
builder.Services.AddHttpClient<DepartmentsClient>(client => client.BaseAddress = apiBaseAddress).AddHttpMessageHandler<AuthorizationHeaderHandler>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseAntiforgery();

app.UseOutputCache();

app.MapStaticAssets();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .RequireAuthorization();

app.MapDefaultEndpoints();
app.MapSignout();

app.Run();