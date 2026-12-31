namespace bateka.games.Engine.Battleship;

/// <summary>Where a ship lies: its top-left cell and direction (across, or down).</summary>
public sealed record ShipPlacement(ShipKind Ship, int Start, bool Horizontal)
{
    public int Length => BattleshipRules.LengthOf(Ship);

    /// <summary>The ship's cells, or null when it doesn't fit on the board.</summary>
    public int[]? Cells() => BattleshipRules.Line(Start, Length, Horizontal);
}
