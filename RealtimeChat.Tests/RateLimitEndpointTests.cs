using System.Net;
using System.Text;
using RealtimeChat.Hubs;

namespace RealtimeChat.Tests;

public class RateLimitEndpointTests
{
    [Fact]
    public async Task HubNegotiate_WhenOverPermitLimit_Returns429()
    {
        await using var factory = new RateLimitWebApplicationFactory();
        using var client = factory.CreateClient();

        var negotiateUri = $"{ChatHub.HubPath}/negotiate?negotiateVersion=1";
        using var body = new StringContent("{}", Encoding.UTF8, "application/json");

        var first = await client.PostAsync(negotiateUri, body);
        var second = await client.PostAsync(negotiateUri, body);
        var third = await client.PostAsync(negotiateUri, body);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, third.StatusCode);
    }
}