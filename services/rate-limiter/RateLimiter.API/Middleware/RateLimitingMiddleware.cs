using RateLimiter.API.Interfaces;
using RateLimiter.API.Models;
using StackExchange.Redis;

namespace RateLimiter.API.Middleware;

public class RateLimitingMiddleware
{
    private readonly RequestDelegate _next;

    public RateLimitingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(
        HttpContext context,
        IRateLimiter rateLimiter,
        IRateLimitConfigService configService)
    {
        var userId = context.User?.Identity?.IsAuthenticated == true
            ? context.User.Identity.Name
            : null;

        var ip = context.Connection.RemoteIpAddress?.ToString();
        var path = context.Request.Path.ToString();

        var config = configService.GetConfig(path);
        var window = TimeSpan.FromSeconds(config.WindowInSeconds);
        try
        {
            // USER LIMIT
            if (userId != null)
            {
                string userKey = $"rate_limit:user:{userId}:{path}";
                var userResult = await rateLimiter.IsAllowedAsync(userKey, config.Limit, window);
                AddHeaders(context, userResult);
                if (!userResult.IsAllowed)
                {
                    await Reject(context, userResult);
                    return;
                }
            }

            // IP LIMIT (always apply)
            string ipKey = $"rate_limit:ip:{ip}:{path}";
            var ipResult = await rateLimiter.IsAllowedAsync(ipKey, config.Limit * 2, window);
            AddHeaders(context, ipResult);
            if (!ipResult.IsAllowed)
            {
                await Reject(context, ipResult);
                return;
            }
        }
        catch (RedisConnectionException)
        {
            // Fail-open: if Redis is down, don't block application traffic.
        }
        catch (RedisTimeoutException)
        {
            // Fail-open on transient Redis timeouts as well.
        }

        await _next(context);
    }
    
    private void AddHeaders(HttpContext context, RateLimitResult result)
    {
        context.Response.Headers["X-RateLimit-Limit"] = result.Limit.ToString();
        context.Response.Headers["X-RateLimit-Remaining"] = result.Remaining.ToString();
        context.Response.Headers["X-RateLimit-Reset"] = result.ResetTimeUnix.ToString();
    }

    private async Task Reject(HttpContext context, RateLimitResult result)
    {
        context.Response.StatusCode = 429;

        var retryAfter = result.ResetTimeUnix - DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        context.Response.Headers["Retry-After"] = retryAfter.ToString();

        await context.Response.WriteAsync("Too many requests. Please try again later.");
    }
}