using Phyros.Configuration.BlazorClient;
using Phyros.Configuration.BlazorClient.Interfaces;
using Phyros.Configuration.BlazorClient.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

string baseAddress = builder.HostEnvironment.BaseAddress;
baseAddress = builder.Configuration["BaseServiceUri"] ?? baseAddress;
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(baseAddress) });

builder.Services.AddScoped<IFeatureToggleService, FeatureToggleService>();
builder.Services.AddMudServices();

await builder.Build().RunAsync();
