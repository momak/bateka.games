namespace bateka.games.Engine.Minesweeper;

/// <param name="MinesAround">Only for an open cell; 0 for the others, so it can't give anything away.</param>
public readonly record struct MinesweeperCell(MinesweeperCellState State, int MinesAround);
