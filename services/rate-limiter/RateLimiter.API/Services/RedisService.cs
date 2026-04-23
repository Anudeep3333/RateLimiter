using StackExchange.Redis;

namespace RateLimiter.API.Services;

public class RedisService: IRedisService
{
    private readonly IDatabase _db;
    public RedisService(IConnectionMultiplexer redis)
    {
        _db = redis.GetDatabase();
    }

    public async Task<long> IncrementAsync(string key)
    {
        return await _db.StringIncrementAsync(key);
    }

    public async Task SetExpiryAsync(string key, TimeSpan expiry)
    {
        await _db.KeyExpireAsync(key,expiry);
    }

    public async Task<long?> GetAsync(string key)
    {
        var value = await _db.StringGetAsync(key);
        return value.HasValue ? (long?)value : null;
    }

    public async Task<long> SortedSetAddAsync(string key,  string value, double score)
    {
        return await _db.SortedSetAddAsync(key, value, score) ? 0 : 1;
    }

    public async Task<long> SortedSetRemoveRangeByScoreAsync(string key, double min, double max)
    {
        return await _db.SortedSetRemoveRangeByScoreAsync(key, min, max); 
    }

    public async Task<long> SortedSetLengthAsync(string key)
    {
        return await _db.SortedSetLengthAsync(key);
    }
}