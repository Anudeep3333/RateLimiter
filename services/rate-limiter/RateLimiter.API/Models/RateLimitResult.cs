namespace RateLimiter.API.Models;

public class RateLimitResult
{
    public bool IsAllowed { get; set; }
    public int Limit { get; set; }
    public long Remaining { get; set; }
    public long ResetTimeUnix { get; set; }
}