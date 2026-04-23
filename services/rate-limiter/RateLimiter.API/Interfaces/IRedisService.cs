namespace RateLimiter.API.Services;

public interface IRedisService
{
    Task<long> IncrementAsync(string key);
    Task SetExpiryAsync(string key, TimeSpan expiry);
    Task<long?> GetAsync(string key);
    Task<long> SortedSetAddAsync(string key,  string value, double score);
    Task<long> SortedSetRemoveRangeByScoreAsync(string key, double min, double max);
    Task<long> SortedSetLengthAsync(string key);
}