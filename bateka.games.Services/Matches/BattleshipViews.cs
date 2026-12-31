using bateka.games.Domain.Entities;
using bateka.games.Engine.Battleship;
using bateka.games.Shared.Contracts.Matches;
using bateka.games.Shared.Matches;

namespace bateka.games.Services.Matches;

/// <summary>What one player of a Battleship match may know — the only way a fleet leaves the server.</summary>
public static class BattleshipViews
{
    /// <summary>Null for other games, for anyone who isn't a player, and while nobody has joined.</summary>
    public static BattleshipViewDto? For(Match match, string viewerId)
    {
        if (!MatchRules.HasFleets(match.Game) || match.OpponentId is null || !MatchPlayers.IsPlayer(match, viewerId)) return null;

        var (mine, theirs) = match.CreatorId == viewerId
            ? (match.CreatorFleet, match.OpponentFleet)
            : (match.OpponentFleet, match.CreatorFleet);

        var view = new BattleshipViewDto
        {
            YourShips = mine is null ? null : BattleshipFleet.FromCodes(mine)?.Ships,
            OpponentPlaced = theirs is not null
        };

        if (BattleshipDuel.For(match) is not { } duel) return view;

        var me = match.FirstPlayerId == viewerId ? MatchSide.First : MatchSide.Second;
        var opponentSea = duel.SeaOf(BattleshipDuel.Other(me));
        var isOver = match.Status == MatchStatus.Finished;

        return view with
        {
            YourSea = duel.SeaOf(me).Cells(),
            OpponentSea = opponentSea.Cells(),
            OpponentShips = opponentSea.Fleet.Ships.Where(ship => isOver || opponentSea.IsSunk(ship.Ship)).ToList(),
            LastShot = duel.LastShot is { } shot
                ? new BattleshipShot(shot.By == me ? BattleshipPlayer.You : BattleshipPlayer.Opponent, shot.Cell, shot.Outcome, shot.Sunk)
                : null
        };
    }
}
