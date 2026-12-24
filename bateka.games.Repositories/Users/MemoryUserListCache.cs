using bateka.games.Services.Abstractions;
using bateka.games.Services.UserIds;

namespace bateka.games.Repositories.Users;

/// <summary>The user list in this process' memory — when no Redis is configured (a local run).</summary>
public sealed class MemoryUserListCache(TimeProvider clock) : IUserListCache
{
    private sealed record Entry(IReadOnlyList<AuthUser> Users, DateTimeOffset ExpiresAt);

    private volatile Entry _entry = new([], DateTimeOffset.MinValue);

    public IReadOnlyList<AuthUser> LastSeen => _entry.Users;

    public Task<IReadOnlyList<AuthUser>?> GetAsync(CancellationToken ct)
    {
        var entry = _entry;
        return Task.FromResult(entry.ExpiresAt > clock.GetUtcNow() ? entry.Users : null);
    }

    public Task SaveAsync(IReadOnlyList<AuthUser> users, CancellationToken ct)
    {
        _entry = new Entry(users, clock.GetUtcNow() + UserListCacheRules.Lifetime);
        return Task.CompletedTask;
    }
}
