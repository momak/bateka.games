using bateka.games.Services.Abstractions;
using bateka.games.Services.UserIds;
using Microsoft.Extensions.Logging;

namespace bateka.games.Services.Users;

/// <summary>
/// The names of the players. Bateka.Auth's user list is cached for a day; it's read again when it has expired, or
/// when a request meets an id that isn't in it (someone who just got an account).
/// </summary>
public sealed class UserDirectory(IUserListCache cache, IAuthUsers auth, UserLookupGate gate, ILogger<UserDirectory> logger)
{
    /// <summary>What the gate remembers when the whole list is missing, not just one id.</summary>
    private const string WholeList = "*";

    /// <summary>A page waits at most this long for Bateka.Auth.</summary>
    private static readonly TimeSpan AuthTimeout = TimeSpan.FromSeconds(3);

    // one read per request is enough
    private IReadOnlyList<AuthUser>? _users;

    /// <summary>The names, sure to include <paramref name="needed"/> if Bateka.Auth knows them.</summary>
    public async Task<PlayerNames> GetNamesAsync(IEnumerable<string> needed, CancellationToken ct)
    {
        var ids = needed.Distinct().ToList();
        _users ??= await cache.GetAsync(ct);

        if (MayAsk(Missing(ids)))
        {
            await gate.Lock.WaitAsync(ct);
            try
            {
                // another request may have read it while this one waited
                _users = await cache.GetAsync(ct);
                var missing = Missing(ids);
                if (MayAsk(missing)) await ReadFromAuthAsync(missing, ct);
            }
            finally
            {
                gate.Lock.Release();
            }
        }

        return new PlayerNames(_users ?? cache.LastSeen);
    }

    private bool MayAsk(List<string> missing) => auth.IsConfigured && missing.Count > 0 && gate.MayAsk(missing);

    private List<string> Missing(List<string> ids)
    {
        if (_users is null) return [WholeList];

        var known = _users.Select(user => user.Id.ToString()).ToHashSet();

        // "former:…" was set aside for good, there's nothing to ask
        return ids.Where(id => Guid.TryParse(id, out _) && !known.Contains(id)).ToList();
    }

    private async Task ReadFromAuthAsync(List<string> missing, CancellationToken ct)
    {
        using var limited = CancellationTokenSource.CreateLinkedTokenSource(ct);
        limited.CancelAfter(AuthTimeout);

        IReadOnlyList<AuthUser> users = [];
        try
        {
            users = await auth.GetAllAsync(limited.Token);
        }
        catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException && !ct.IsCancellationRequested)
        {
            logger.LogWarning("Couldn't read the users from Bateka.Auth, using the last names seen: {Error}", ex.Message);
        }

        // there's always at least the admin; an empty answer must not turn everyone into a nickname
        var answered = users.Count > 0;
        // a list that was missing altogether is there now; asking again is right if it disappears (Redis flushed)
        gate.Asked(answered ? missing.Where(subject => subject != WholeList) : missing, answered);
        if (!answered) return;

        _users = users;
        await cache.SaveAsync(users, ct);
    }
}
