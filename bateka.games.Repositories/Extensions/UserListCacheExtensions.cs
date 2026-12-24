using bateka.games.Repositories.Users;
using bateka.games.Services.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace bateka.games.Repositories.Extensions;

public static class UserListCacheExtensions
{
    /// <summary>A missing Redis must never slow down a page.</summary>
    private const int ConnectTimeoutMs = 3000;
    private const int CommandTimeoutMs = 2000;

    /// <summary>
    /// Where the user names are kept: the shared Redis when <paramref name="redisConnection"/> is set
    /// (StackExchange.Redis format), else in memory (a local run). Doesn't block startup, reconnects by itself.
    /// </summary>
    public static IServiceCollection AddGamesUserListCache(this IServiceCollection services, string? redisConnection)
    {
        if (string.IsNullOrWhiteSpace(redisConnection))
        {
            services.AddSingleton<IUserListCache, MemoryUserListCache>();
            return services;
        }

        var configuration = ConfigurationOptions.Parse(redisConnection);
        configuration.AbortOnConnectFail = false;
        configuration.ConnectTimeout = ConnectTimeoutMs;
        configuration.SyncTimeout = CommandTimeoutMs;
        configuration.AsyncTimeout = CommandTimeoutMs;

        // while disconnected: fail at once instead of waiting for the timeout
        configuration.BacklogPolicy = BacklogPolicy.FailFast;

        services.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect(configuration));
        services.AddSingleton<IUserListCache, RedisUserListCache>();
        return services;
    }
}
