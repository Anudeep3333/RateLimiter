using RateLimiter.API.Interfaces;
using RateLimiter.API.Models;

namespace RateLimiter.API.Services;

public class FixedWindowRateLimiter : IRateLimiter
{
    private readonly IRedisService _redis;

    public FixedWindowRateLimiter(IRedisService redis)
    {
        _redis = redis;
    }

    public async Task<RateLimitResult> IsAllowedAsync(string key, int limit, TimeSpan window)
    {
        var now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        var count = await _redis.IncrementAsync(key);
        var windowStart = now - (long)window.TotalMilliseconds;
        if (count == 1)
        {
            await _redis.SetExpiryAsync(key,window);
        }
        var remaining = limit - count;

        if (count > limit)
        {
            return new RateLimitResult
            {
                IsAllowed = false,
                Limit = limit,
                Remaining = 0,
                ResetTimeUnix = (windowStart + (long)window.TotalMilliseconds) / 1000
            };
        }
        return new RateLimitResult
        {
            IsAllowed = true,
            Limit = limit,
            Remaining = remaining - 1,
            ResetTimeUnix = (now + (long)window.TotalMilliseconds) / 1000
        };
    }
}