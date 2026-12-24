using bateka.games.Shared.Contracts.Matches;

namespace bateka.games.Services.Abstractions;

/// <summary>
/// Tells everyone watching a match that it changed (SignalR, in the Api). Called after the change is
/// saved; never fails the caller — a missed push is caught up by the client's next read.
/// </summary>
public interface IMatchNotifier
{
    /// <param name="userIds">Everyone in the match (the invited player too), by user id — the dto only has names.</param>
    Task MatchChangedAsync(MatchDto match, IReadOnlyCollection<string> userIds, CancellationToken ct);
}
