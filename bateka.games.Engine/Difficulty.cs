namespace bateka.games.Engine;

/// <summary>
/// How hard the computer plays (Tic Tac Toe, Connect Four, Dots and Boxes, Battleship) — or, in
/// Minesweeper, how big the board is.
/// </summary>
public enum Difficulty
{
    /// <summary>Random moves.</summary>
    Easy,

    /// <summary>Sometimes smart: wins or blocks when it sees it, otherwise random.</summary>
    Medium,

    /// <summary>Searches ahead (minimax).</summary>
    Hard
}
