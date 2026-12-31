using bateka.games.Engine.Battleship;

namespace bateka.games.Engine.Tests.Battleship;

/// <summary>A fixed fleet: every ship across from the left edge, rows 0, 2, 4, 6, 8 (longest first).</summary>
internal static class Fleets
{
    public static BattleshipFleet Rows() =>
        BattleshipFleet.From(BattleshipRules.Ships.Select((ship, i) => new ShipPlacement(ship, i * 20, Horizontal: true)))!;

    public static IEnumerable<int> CellsOf(BattleshipFleet fleet) => fleet.Ships.SelectMany(ship => ship.Cells()!);
}
