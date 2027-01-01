namespace RealtimeChat.Options;

public sealed class RateLimitingOptions
{
    public const string SectionName = "RateLimiting";

    public RateLimitPolicyOptions ChatHub { get; init; } = new();
}

public sealed class RateLimitPolicyOptions
{
    public int PermitLimit { get; init; } = 30;

    public int WindowSeconds { get; init; } = 60;
}