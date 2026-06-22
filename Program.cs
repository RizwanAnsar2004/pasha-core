
using Hangfire;
using Hangfire.AspNetCore;
using Hangfire.Dashboard;
using Hangfire.Dashboard.BasicAuthorization;
using Hangfire.Redis.StackExchange;
using Microsoft.EntityFrameworkCore;
using Pasha_Core.Data;
using Pasha_Core.Services;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// EF Core — Supabase (PostgreSQL via Npgsql)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("SupabaseConnection")));

// Email sending + background email job
builder.Services.AddScoped<EmailService>();
builder.Services.AddScoped<EmailJob>();

// Use an explicit IPv4 endpoint by default: "localhost" resolves to ::1 (IPv6)
// first on Windows, where Redis often isn't listening, which makes Hangfire
// enqueue hang. Override via the "Redis" config key if needed.
var redisConnection = builder.Configuration.GetValue<string?>("Redis") ?? "127.0.0.1:6379";
var connection = ConnectionMultiplexer.Connect(new ConfigurationOptions
{
    EndPoints = { redisConnection },
    AbortOnConnectFail = false,
});

//redis
builder.Services.AddHangfire(configuration => configuration
        .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
        .UseSimpleAssemblyNameTypeSerializer()
        .UseRecommendedSerializerSettings()
        .UseRedisStorage(connection, new RedisStorageOptions()
        {
            Prefix = builder.Configuration.GetValue<string?>("HangfirePrefix") ?? "Pasha-Dev",
        }));
builder.Services.AddHangfireServer();


var app = builder.Build();



// Configure the HTTP request pipeline.

app.UseAuthorization();

// Hangfire dashboard at /hangfire (basic auth; configure via HangfireDashboard:User / :Password)
app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization = new[]
    {
        new BasicAuthAuthorizationFilter(new BasicAuthAuthorizationFilterOptions
        {
            RequireSsl = false,
            SslRedirect = false,
            LoginCaseSensitive = true,
            Users = new[]
            {
                new BasicAuthAuthorizationUser
                {
                    Login = builder.Configuration.GetValue<string?>("HangfireDashboard:User") ?? "admin",
                    PasswordClear = builder.Configuration.GetValue<string?>("HangfireDashboard:Password") ?? "admin",
                }
            }
        })
    }
});

app.MapControllers();

app.Run();
