using bateka.games.Services.Abstractions;
using bateka.games.Shared.Contracts.Matches;
using bateka.games.Shared.Realtime;
using Microsoft.AspNetCore.SignalR;

namespace bateka.games.Api.Hubs;

/// <summary>
/// Sends a changed match to its players wherever they are (the match page, "Your matches", the invite
/// pop-up) — each player only their own view. Others who have the link open just hear that the invite
/// is closed. A failed push is logged, never thrown: the change is already saved.
/// </summary>
public sealed class MatchHubNotifier(IHubContext<MatchHub> hub, ILogger<MatchHubNotifier> logger) : IMatchNotifier
{
    public async Task MatchChangedAsync(Guid matchId, IReadOnlyDictionary<string, MatchDto> views, CancellationToken ct)
    {
        try
        {
            // a connection's user is the id (ForwardedUserIdProvider)
            foreach (var (userId, view) in views)
            {
                await hub.Clients.User(userId).SendAsync(MatchHubContract.MyMatchChanged, view, ct);
            }

            // last, so the players already have their update; the group may hold people who aren't in the match
            if (views.Values.All(view => view.Status != MatchStatus.Waiting))
            {
                await hub.Clients.Group(MatchGroups.For(matchId)).SendAsync(MatchHubContract.InviteClosed, matchId, ct);
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogWarning(ex, "Couldn't push match {MatchId}", matchId);
        }
    }
}
