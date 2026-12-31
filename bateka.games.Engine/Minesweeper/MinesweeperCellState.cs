namespace bateka.games.Engine.Minesweeper;

/// <summary>What a cell looks like to the player.</summary>
public enum MinesweeperCellState
{
    Covered,
    Flagged,
    Open,

    /// <summary>After a loss: a mine you hadn't flagged.</summary>
    Mine,

    /// <summary>After a loss: the mine you dug up.</summary>
    Exploded,

    /// <summary>After a loss: a flag where there was no mine.</summary>
    WrongFlag
}
