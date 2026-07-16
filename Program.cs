using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using TajMuhammadPortfolio;
using TajMuhammadPortfolio.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddSingleton<PortfolioDataService>();
builder.Services.AddSingleton<ImagePreviewService>();

await builder.Build().RunAsync();
