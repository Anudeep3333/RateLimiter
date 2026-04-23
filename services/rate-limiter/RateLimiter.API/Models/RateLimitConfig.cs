namespace RateLimiter.API.Models;

public class RateLimitConfig
{
    public string Endpoint { get; set; }
    public int Limit { get; set; }
    public int WindowInSeconds { get; set; }
}