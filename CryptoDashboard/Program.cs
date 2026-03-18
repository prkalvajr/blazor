using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using CryptoDashboard.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// Register CoinGecko HTTP client
var coinGeckoConfig = builder.Configuration.GetSection("CoinGecko");
var baseUrl = coinGeckoConfig["BaseUrl"] ?? "https://api.coingecko.com/api/v3/";
var apiKey = coinGeckoConfig["ApiKey"] ?? string.Empty;
var apiKeyHeader = coinGeckoConfig["ApiKeyHeader"] ?? "x-cg-demo-api-key";

builder.Services.AddHttpClient<CoinGeckoService>(client =>
{
    client.BaseAddress = new Uri(baseUrl);
    if (!string.IsNullOrWhiteSpace(apiKey))
        client.DefaultRequestHeaders.Add(apiKeyHeader, apiKey);
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();
