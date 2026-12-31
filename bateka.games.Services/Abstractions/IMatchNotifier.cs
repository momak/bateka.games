using bateka.games.Shared.Contracts.Matches;

namespace bateka.games.Services.Abstractions;

/// <summary>
/// Tells everyone a match concerns that it changed (SignalR, in the Api). Called after the change is
/// saved; never fails the caller — a missed push is caught up by the client's next read.
/// </summary>
public interface IMatchNotifier
{
    /// <param name="views">What each person in the match (the invited player too) gets, by user id. Never mix them up:
    /// in Battleship a view holds that player's secrets.</param>
    Task MatchChangedAsync(Guid matchId, IReadOnlyDictionary<string, MatchDto> views, CancellationToken ct);
}
