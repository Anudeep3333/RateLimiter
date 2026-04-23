using RateLimiter.API.Interfaces;
using RateLimiter.API.Middleware;
using RateLimiter.API.Services;
using StackExchange.Redis;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);


var jwtConfig = builder.Configuration.GetSection("Jwt");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateIssuerSigningKey = true,
        ValidateLifetime = true,
        ValidIssuer = jwtConfig["Issuer"],
        ValidAudience = jwtConfig["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtConfig["Key"])
        )
    };
});

builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
{
    var config = builder.Configuration["Redis:ConnectionString"];
    if (string.IsNullOrWhiteSpace(config))
    {
        throw new InvalidOperationException("Redis:ConnectionString is missing in configuration.");
    }

    var options = ConfigurationOptions.Parse(config);
    options.AbortOnConnectFail = false;
    return ConnectionMultiplexer.Connect(options);
});

builder.Services.AddScoped<IRateLimiter, FixedWindowRateLimiter>();
builder.Services.AddScoped<IRateLimiter, SlidingWindowRateLimiter>();
builder.Services.AddScoped<IRedisService, RedisService>();
builder.Services.AddSingleton<IRateLimitConfigService, RateLimitConfigService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseHttpsRedirection();
app.UseAuthentication();
app.UseWhen(
    context => !context.Request.Path.StartsWithSegments("/swagger"),
    branch => branch.UseMiddleware<RateLimitingMiddleware>());
app.UseAuthorization();
app.MapControllers();

app.Run();
