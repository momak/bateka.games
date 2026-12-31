namespace bateka.games.Engine.Minesweeper;

/// <summary>A board: its size and how many mines it hides.</summary>
public sealed record MinesweeperSetup(int Rows, int Columns, int Mines)
{
    public int CellCount => Rows * Columns;

    /// <summary>The cells to open to win.</summary>
    public int SafeCells => CellCount - Mines;
}
