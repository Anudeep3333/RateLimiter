using RateLimiter.API.Models;

namespace RateLimiter.API.Interfaces;

public interface IRateLimitConfigService
{
    RateLimitConfig GetConfig(string path);
}