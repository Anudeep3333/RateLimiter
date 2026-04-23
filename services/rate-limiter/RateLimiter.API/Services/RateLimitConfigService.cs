using RateLimiter.API.Interfaces;
using RateLimiter.API.Models;

namespace RateLimiter.API.Services;

public class RateLimitConfigService: IRateLimitConfigService
{
    private readonly List<RateLimitConfig> _configs;

    public RateLimitConfigService(IConfiguration config)
    {
        _configs = config.GetSection("RateLimiting").Get<List<RateLimitConfig>>() ?? new();
    }

    public RateLimitConfig GetConfig(string path)
    {
        return _configs.FirstOrDefault(c => path.StartsWith(c.Endpoint))
               ?? new RateLimitConfig
               {
                   Limit = 100,
                   WindowInSeconds = 60
               };
    }
}