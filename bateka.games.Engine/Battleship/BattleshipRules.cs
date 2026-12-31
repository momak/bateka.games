namespace bateka.games.Engine.Battleship;

/// <summary>
/// The classic game: a 10×10 sea and five ships (5, 4, 3, 3, 2). Ships lie straight, may touch but
/// not overlap. A hit means you shoot again. Cells are plain numbers, row by row: <c>row · Size + col</c>.
/// </summary>
public static class BattleshipRules
{
    public const int Size = 10;
    public const int CellCount = Size * Size;

    /// <summary>Every cell with a ship on it: also the fewest shots that can win.</summary>
    public const int FleetCells = 17;

    public static IReadOnlyList<ShipKind> Ships { get; } =
        [ShipKind.Carrier, ShipKind.Battleship, ShipKind.Cruiser, ShipKind.Submarine, ShipKind.Destroyer];

    public static int LengthOf(ShipKind ship) => ship switch
    {
        ShipKind.Carrier => 5,
        ShipKind.Battleship => 4,
        ShipKind.Cruiser or ShipKind.Submarine => 3,
        ShipKind.Destroyer => 2,
        _ => throw new ArgumentOutOfRangeException(nameof(ship), ship, "Not a ship of the fleet.")
    };

    public static bool IsOnBoard(int cell) => cell is >= 0 and < CellCount;

    public static int Cell(int row, int col) => row * Size + col;

    public static int Row(int cell) => cell / Size;

    public static int Col(int cell) => cell % Size;

    /// <summary>The cells above, below, left and right (fewer at the edges).</summary>
    public static IEnumerable<int> Neighbours(int cell)
    {
        if (Row(cell) > 0) yield return cell - Size;
        if (Row(cell) < Size - 1) yield return cell + Size;
        if (Col(cell) > 0) yield return cell - 1;
        if (Col(cell) < Size - 1) yield return cell + 1;
    }

    /// <summary>
    /// The cells of a straight line of <paramref name="length"/> from <paramref name="start"/> to the
    /// right or down; null when it would leave the board.
    /// </summary>
    public static int[]? Line(int start, int length, bool horizontal)
    {
        if (!IsOnBoard(start)) return null;

        var room = Size - (horizontal ? Col(start) : Row(start));
        if (room < length) return null;

        var step = horizontal ? 1 : Size;
        return Enumerable.Range(0, length).Select(i => start + i * step).ToArray();
    }
}
