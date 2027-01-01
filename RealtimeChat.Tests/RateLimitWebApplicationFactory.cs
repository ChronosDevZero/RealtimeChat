using Microsoft.AspNetCore.Hosting;

namespace RealtimeChat.Tests;

/// <summary>
/// Uses <c>appsettings.Testing.json</c> for tight hub negotiate limits (429 tests).
/// </summary>
public sealed class RateLimitWebApplicationFactory : CustomWebApplicationFactory
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.UseEnvironment("Testing");
    }
}