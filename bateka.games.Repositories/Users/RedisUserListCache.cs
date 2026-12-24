using System.Text.Json;
using bateka.games.Services.Abstractions;
using bateka.games.Services.UserIds;
using bateka.games.Shared.Json;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace bateka.games.Repositories.Users;

/// <summary>The user list in the shared Redis (bateka-net). While Redis is down the last list seen is used.</summary>
public sealed class RedisUserListCache(IConnectionMultiplexer redis, ILogger<RedisUserListCache> logger) : IUserListCache
{
    private volatile IReadOnlyList<AuthUser> _lastSeen = [];

    public IReadOnlyList<AuthUser> LastSeen => _lastSeen;

    public async Task<IReadOnlyList<AuthUser>?> GetAsync(CancellationToken ct)
    {
        try
        {
            var value = await redis.GetDatabase().StringGetAsync(UserListCacheRules.Key);
            if (!value.HasValue) return null;

            var users = JsonSerializer.Deserialize<List<AuthUser>>(value.ToString(), GamesJson.Options);
            if (users is null) return null;

            _lastSeen = users;
            return users;
        }
        catch (Exception ex) when (ex is RedisException or TimeoutException or JsonException)
        {
            logger.LogWarning("Couldn't read the user names from Redis, using the last ones seen: {Error}", ex.Message);
            return _lastSeen.Count > 0 ? _lastSeen : null;
        }
    }

    public async Task SaveAsync(IReadOnlyList<AuthUser> users, CancellationToken ct)
    {
        _lastSeen = users;
        try
        {
            var json = JsonSerializer.Serialize(users, GamesJson.Options);
            await redis.GetDatabase().StringSetAsync(UserListCacheRules.Key, json, UserListCacheRules.Lifetime);
        }
        catch (Exception ex) when (ex is RedisException or TimeoutException)
        {
            logger.LogWarning("Couldn't store the user names in Redis: {Error}", ex.Message);
        }
    }
}
