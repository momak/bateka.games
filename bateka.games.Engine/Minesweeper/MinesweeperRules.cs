namespace bateka.games.Engine.Minesweeper;

/// <summary>
/// The three boards and how cells touch. A cell is row · columns + column. The boards are taller than
/// wide on purpose: they fit a phone without scrolling sideways (the classic Hard board is 30 wide).
/// </summary>
public static class MinesweeperRules
{
    private static readonly MinesweeperSetup Easy = new(Rows: 8, Columns: 8, Mines: 10);
    private static readonly MinesweeperSetup Medium = new(Rows: 12, Columns: 9, Mines: 18);
    private static readonly MinesweeperSetup Hard = new(Rows: 16, Columns: 10, Mines: 32);

    public static MinesweeperSetup SetupFor(Difficulty difficulty) => difficulty switch
    {
        Difficulty.Easy => Easy,
        Difficulty.Medium => Medium,
        Difficulty.Hard => Hard,
        _ => throw new ArgumentOutOfRangeException(nameof(difficulty), difficulty, "Not a Minesweeper board.")
    };

    /// <summary>The up to eight cells around a cell.</summary>
    public static IEnumerable<int> Neighbours(MinesweeperSetup setup, int cell)
    {
        var (row, column) = (cell / setup.Columns, cell % setup.Columns);

        for (var r = Math.Max(0, row - 1); r <= Math.Min(setup.Rows - 1, row + 1); r++)
        {
            for (var c = Math.Max(0, column - 1); c <= Math.Min(setup.Columns - 1, column + 1); c++)
            {
                var neighbour = r * setup.Columns + c;
                if (neighbour != cell) yield return neighbour;
            }
        }
    }
}
