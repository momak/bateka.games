using bateka.games.Domain.Entities;
using bateka.games.Shared.Contracts.Matches;
using bateka.games.Shared.Matches;

namespace bateka.games.Services.Matches;

/// <summary>
/// The clock's rules: the player to move (or the one without a fleet) loses when their time is up; an invite nobody joined is
/// cancelled after a day. Used on every read and move (so a late clock tick never lets a late move
/// in) and by the background clock.
/// </summary>
public static class MatchTimeouts
{
    /// <summary>Ends the match if its time is up. True when it changed it.</summary>
    public static bool Apply(Match match, DateTime now)
    {
        if (match.Status == MatchStatus.Playing && match.MoveDeadline is { } deadline && now >= deadline)
        {
            var late = MatchPlayers.ToMove(match)!;
            MatchEnding.Finish(match, MatchPlayers.Other(match, late), MatchEndReason.TimedOut, deadline);
            return true;
        }

        if (match.Status == MatchStatus.Placing && match.MoveDeadline is { } placeBy && now >= placeBy)
        {
            // one fleet is there: its owner waited long enough and wins. None: nobody started.
            if (match.CreatorFleet is not null) MatchEnding.Finish(match, match.CreatorId, MatchEndReason.TimedOut, placeBy);
            else if (match.OpponentFleet is not null) MatchEnding.Finish(match, match.OpponentId, MatchEndReason.TimedOut, placeBy);
            else MatchEnding.Cancel(match, MatchEndReason.FleetsNotPlaced, placeBy);
            return true;
        }

        if (match.Status == MatchStatus.Waiting && now >= InviteExpiresAt(match))
        {
            MatchEnding.Cancel(match, MatchEndReason.InviteExpired, InviteExpiresAt(match));
            return true;
        }

        return false;
    }

    public static DateTime InviteExpiresAt(Match match) => match.CreatedAt + MatchLimits.InviteLifetime;
}
