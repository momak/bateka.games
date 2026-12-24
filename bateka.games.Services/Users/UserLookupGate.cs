using System.Collections.Concurrent;

namespace bateka.games.Services.Users;

/// <summary>
/// Keeps requests from asking Bateka.Auth the same thing over and over: a deleted player's id is never found,
/// and Bateka.Auth can be down. Also lets one request ask while the others wait for its answer. One per app.
/// </summary>
public sealed class UserLookupGate(TimeProvider clock)
{
    private static readonly TimeSpan PauseAfterAnswer = TimeSpan.FromHours(1);
    private static readonly TimeSpan PauseAfterFailure = TimeSpan.FromSeconds(30);

    private readonly ConcurrentDictionary<string, DateTimeOffset> _askAgainAt = new();

    /// <summary>Held while asking.</summary>
    public SemaphoreSlim Lock { get; } = new(1, 1);

    /// <summary>True when at least one of these wasn't asked about lately — a new user always is.</summary>
    public bool MayAsk(IReadOnlyCollection<string> subjects)
    {
        var now = clock.GetUtcNow();
        return subjects.Any(subject => !_askAgainAt.TryGetValue(subject, out var at) || at <= now);
    }

    public void Asked(IEnumerable<string> subjects, bool answered)
    {
        var at = clock.GetUtcNow() + (answered ? PauseAfterAnswer : PauseAfterFailure);
        foreach (var subject in subjects) _askAgainAt[subject] = at;
    }
}
