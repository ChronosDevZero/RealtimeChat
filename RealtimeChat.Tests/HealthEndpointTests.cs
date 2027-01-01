using System.Net;
using System.Net.Http.Json;

namespace RealtimeChat.Tests;

public class HealthEndpointTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public HealthEndpointTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetHealth_ReturnsOk_WithHealthyStatus()
    {
        var response = await _client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<HealthResponse>();
        Assert.NotNull(body);
        Assert.Equal("healthy", body.Status);
    }

    [Fact]
    public async Task GetApiInfo_ReturnsOk_WithName()
    {
        var response = await _client.GetAsync("/api");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<ApiInfoResponse>();
        Assert.NotNull(body);
        Assert.Equal("RealtimeChat", body.Name);
        Assert.False(string.IsNullOrWhiteSpace(body.Version));
    }

    private sealed record HealthResponse(string Status);

    private sealed record ApiInfoResponse(string Name, string Version);
}