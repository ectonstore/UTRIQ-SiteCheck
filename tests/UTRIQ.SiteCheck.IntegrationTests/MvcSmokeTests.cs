using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace UTRIQ.SiteCheck.IntegrationTests;

public sealed class MvcSmokeTests
{
    [Fact]
    public async Task Homepage_and_health_route_return_success()
    {
        var dataPath = Path.Combine(Path.GetTempPath(), "utriq-sitecheck-test-" + Guid.NewGuid().ToString("N"));
        using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.ConfigureAppConfiguration((_, config) =>
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Storage:DataDirectory"] = dataPath
                }));
        });
        var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        var home = await client.GetAsync("/");
        Assert.True(home.IsSuccessStatusCode, $"Unexpected HTTP status: {home.StatusCode}");
        var html = await home.Content.ReadAsStringAsync();
        Assert.Contains("UTRIQ", html);
        Assert.Contains("name=\"Url\"", html);
        var health = await client.GetAsync("/health");
        Assert.True(health.IsSuccessStatusCode);
        client.Dispose();
        try { Directory.Delete(dataPath, recursive: true); } catch (IOException) { /* cleanup best effort */ }
    }
}
