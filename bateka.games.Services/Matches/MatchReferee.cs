using bateka.games.Domain.Entities;
using bateka.games.Shared.Matches;

namespace bateka.games.Services.Matches;

/// <summary>
/// The rules for a stored match, whatever the game: <see cref="MatchRules"/> for the open ones,
/// <see cref="BattleshipDuel"/> for the one with secret fleets.
/// </summary>
public static class MatchReferee
{
    public static MatchSide SideToMove(Match match) =>
        MatchRules.HasFleets(match.Game)
            ? Duel(match).ToMove
            : MatchRules.SideToMove(match.Game, match.Moves, match.BoardSize);

    /// <summary>Whether <paramref name="move"/> can be played next.</summary>
    public static MatchMoveCheck Check(Match match, int move) =>
        MatchRules.HasFleets(match.Game)
            ? Duel(match).Check(move)
            : MatchRules.Check(match.Game, match.Moves, move, match.BoardSize);

    /// <summary>Whether the moves so far ended it, and who won (Battleship has no draws).</summary>
    public static (MatchSide? Winner, bool IsDraw) Outcome(Match match)
    {
        if (MatchRules.HasFleets(match.Game)) return (Duel(match).Winner, false);

        var position = MatchRules.Replay(match.Game, match.Moves, match.BoardSize);
        return (position.Winner, position.IsDraw);
    }

    private static BattleshipDuel Duel(Match match) =>
        BattleshipDuel.For(match) ?? throw new InvalidOperationException($"Match {match.Id} is played without both fleets.");
}
