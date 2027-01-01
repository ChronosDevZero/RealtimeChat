using RealtimeChat.DependencyInjection;
using RealtimeChat.Hubs;
using RealtimeChat.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddRealtimeChatApi(builder.Configuration);
builder.Services.AddSignalR();

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseRateLimiter();

app.UseAuthorization();

app.MapControllers();
app.MapHub<ChatHub>(ChatHub.HubPath).RequireRateLimiting(RateLimitingPolicies.ChatHub);

app.Run();

public partial class Program;
