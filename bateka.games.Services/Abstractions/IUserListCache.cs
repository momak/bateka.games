using bateka.games.Services.UserIds;

namespace bateka.games.Services.Abstractions;

/// <summary>Bateka.Auth's user list, kept for a day. Never throws: a cache that's down reads as the last list seen.</summary>
public interface IUserListCache
{
    /// <summary>The list, or null when it has expired or was never read.</summary>
    Task<IReadOnlyList<AuthUser>?> GetAsync(CancellationToken ct);

    Task SaveAsync(IReadOnlyList<AuthUser> users, CancellationToken ct);

    /// <summary>The last list this process saw, however old — for when Bateka.Auth can't be read. Empty at first.</summary>
    IReadOnlyList<AuthUser> LastSeen { get; }
}
