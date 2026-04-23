using RateLimiter.API.Models;

namespace RateLimiter.API.Interfaces;

public interface IRateLimiter
{
    Task<RateLimitResult> IsAllowedAsync(string key,int limit, TimeSpan window);
}