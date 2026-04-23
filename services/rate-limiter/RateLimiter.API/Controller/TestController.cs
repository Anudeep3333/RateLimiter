using Microsoft.AspNetCore.Mvc;
using RateLimiter.API.Services;
namespace RateLimiter.API.Controller;

[ApiController]
[Route("api/[Controller]")]
public class TestController : ControllerBase
{
    private readonly IRedisService _redis;

    public TestController(IRedisService redis)
    {
        _redis = redis;
    }

    [HttpGet("increment")]
    public async Task<IActionResult> Increment()
    {
        var count = await _redis.IncrementAsync("test_key");
        return Ok(new { count });
    }
}