using Microsoft.AspNetCore.SignalR;

namespace RealtimeChat.Hubs;

public class ChatHub : Hub
{
    public const string HubPath = "/hubs/chat";

    public const string ReceiveMessageMethod = "ReceiveMessage";

    public async Task SendMessage(string user, string message)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            throw new HubException("Message is required.");
        }

        var displayName = string.IsNullOrWhiteSpace(user) ? "Anonymous" : user.Trim();
        await Clients.All.SendAsync(
            ReceiveMessageMethod,
            displayName,
            message.Trim(),
            DateTimeOffset.UtcNow);
    }
}