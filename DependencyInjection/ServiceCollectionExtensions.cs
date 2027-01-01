using Microsoft.AspNetCore.RateLimiting;
using RealtimeChat.Options;
using RealtimeChat.RateLimiting;

namespace RealtimeChat.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddRealtimeChatApi(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<RateLimitingOptions>(configuration.GetSection(RateLimitingOptions.SectionName));

        var rateOptions = configuration.GetSection(RateLimitingOptions.SectionName).Get<RateLimitingOptions>()
            ?? new RateLimitingOptions();

        services.AddRateLimiter(limiter =>
        {
            limiter.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            limiter.AddFixedWindowLimiter(RateLimitingPolicies.ChatHub, options =>
            {
                options.Window = TimeSpan.FromSeconds(rateOptions.ChatHub.WindowSeconds);
                options.PermitLimit = rateOptions.ChatHub.PermitLimit;
                options.QueueLimit = 0;
            });
        });

        return services;
    }
}