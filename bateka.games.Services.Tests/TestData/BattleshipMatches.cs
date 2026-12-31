using bateka.games.Domain.Entities;
using bateka.games.Engine.Battleship;
using bateka.games.Shared.Contracts.Games;
using bateka.games.Shared.Contracts.Matches;

namespace bateka.games.Services.Tests.TestData;

/// <summary>
/// Battleship matches between Ana (created it, shoots first) and "me". Ana's ships lie across from
/// the left edge in rows A–E, longest first; mine the same in rows F–J.
/// </summary>
public static class BattleshipMatches
{
    /// <summary>Every cell with a ship of Ana's; the destroyer is on 40 and 41.</summary>
    public static readonly int[] AnasShipCells = [0, 1, 2, 3, 4, 10, 11, 12, 13, 20, 21, 22, 30, 31, 32, 40, 41];

    /// <summary>Water in both fleets.</summary>
    public const int Water = 99;

    public static List<int> AnasFleet => Rows(0);

    public static List<int> MyFleet => Rows(5);

    public static Match Placing()
    {
        var match = Matches.Playing([]);
        match.Game = GameKind.Battleship;
        match.Status = MatchStatus.Placing;
        match.StartedAt = null;
        return match;
    }

    public static Match Playing(params int[] shots)
    {
        var match = Matches.Playing(shots);
        match.Game = GameKind.Battleship;
        match.CreatorFleet = AnasFleet;
        match.OpponentFleet = MyFleet;
        return match;
    }

    private static List<int> Rows(int first) =>
        Enumerable.Range(first, BattleshipRules.Ships.Count).Select(row => BattleshipRules.Cell(row, 0)).ToList();
}
