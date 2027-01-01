using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.SignalR.Client;
using RealtimeChat.Hubs;

namespace RealtimeChat.Tests;

public class ChatHubTests
{
    [Fact]
    public async Task SendMessage_BroadcastsReceiveMessage_ToCaller()
    {
        await using var factory = new CustomWebApplicationFactory();

        var connection = new HubConnectionBuilder()
            .WithUrl(new Uri(factory.Server.BaseAddress, ChatHub.HubPath.TrimStart('/')), options =>
            {
                options.HttpMessageHandlerFactory = _ => factory.Server.CreateHandler();
            })
            .Build();

        var received = new TaskCompletionSource<(string User, string Message)>(TaskCreationOptions.RunContinuationsAsynchronously);

        connection.On<string, string, DateTimeOffset>(
            ChatHub.ReceiveMessageMethod,
            (user, message, _) => received.TrySetResult((user, message)));

        await connection.StartAsync();

        await connection.InvokeAsync("SendMessage", "tester", "hello hub");

        var result = await received.Task.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.Equal("tester", result.User);
        Assert.Equal("hello hub", result.Message);

        await connection.DisposeAsync();
    }

    [Fact]
    public async Task SendMessage_EmptyMessage_ThrowsHubException()
    {
        await using var factory = new CustomWebApplicationFactory();

        var connection = new HubConnectionBuilder()
            .WithUrl(new Uri(factory.Server.BaseAddress, ChatHub.HubPath.TrimStart('/')), options =>
            {
                options.HttpMessageHandlerFactory = _ => factory.Server.CreateHandler();
            })
            .Build();

        await connection.StartAsync();

        var ex = await Assert.ThrowsAsync<Microsoft.AspNetCore.SignalR.HubException>(
            () => connection.InvokeAsync("SendMessage", "tester", "   "));

        Assert.Contains("required", ex.Message, StringComparison.OrdinalIgnoreCase);

        await connection.DisposeAsync();
    }
}