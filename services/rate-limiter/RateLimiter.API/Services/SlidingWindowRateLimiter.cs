using RateLimiter.API.Interfaces;
using RateLimiter.API.Models;

namespace RateLimiter.API.Services;

public class SlidingWindowRateLimiter : IRateLimiter
{
    private readonly IRedisService _redis;

    public SlidingWindowRateLimiter(IRedisService redis)
    {
        _redis = redis;
    }

    public async Task<RateLimitResult> IsAllowedAsync(string key, int limit, TimeSpan window)
    {
        var now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        var windowStart = now - (long)window.TotalMilliseconds;

        // Remove old requests
        await _redis.SortedSetRemoveRangeByScoreAsync(key, 0, windowStart);

        // Count current requests
        var count = await _redis.SortedSetLengthAsync(key);

        var remaining = limit - count;
        Console.WriteLine(count + " - " + remaining+ " -" + limit);

        if (count >= limit)
        {
            return new RateLimitResult
            {
                IsAllowed = false,
                Limit = limit,
                Remaining = 0,
                ResetTimeUnix = (windowStart + (long)window.TotalMilliseconds) / 1000
            };
        }

        // Add request
        await _redis.SortedSetAddAsync(key, now.ToString(), now);

        return new RateLimitResult
        {
            IsAllowed = true,
            Limit = limit,
            Remaining = remaining - 1,
            ResetTimeUnix = (now + (long)window.TotalMilliseconds) / 1000
        };
    }
}