using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;
using Blazored.LocalStorage;
using JobBoard.Client;
using JobBoard.Client.Services.Auth;
using JobBoard.Client.Services.Api;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

var apiBaseUrl = builder.Configuration["ApiBaseUrl"] ?? "https://localhost:7000";

// Add local storage service
builder.Services.AddBlazoredLocalStorage();

// Add auth services
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<CustomAuthenticationStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<CustomAuthenticationStateProvider>());
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<CustomAuthorizationMessageHandler>();

// Configure HttpClient with authorization handler
builder.Services.AddScoped(sp =>
{
    var handler = sp.GetRequiredService<CustomAuthorizationMessageHandler>();
    return new HttpClient(handler) { BaseAddress = new Uri(apiBaseUrl) };
});

// Add API clients
builder.Services.AddScoped<IJobApiClient, JobApiClient>();
builder.Services.AddScoped<IApplicationApiClient, ApplicationApiClient>();
builder.Services.AddScoped<IProfileApiClient, ProfileApiClient>();
builder.Services.AddScoped<ICategoryApiClient, CategoryApiClient>();
builder.Services.AddScoped<IAdminApiClient, AdminApiClient>();

// Add existing services
builder.Services.AddScoped<JobBoard.Client.Services.IJobService, JobBoard.Client.Services.JobService>();

// Add authorization
builder.Services.AddAuthorizationCore();

await builder.Build().RunAsync();
