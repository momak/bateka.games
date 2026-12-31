namespace bateka.games.Engine.Battleship;

public enum ShotOutcome
{
    /// <summary>Off the board, or already shot at: nothing happened.</summary>
    NotAllowed,

    Miss,
    Hit,

    /// <summary>A hit that took the ship's last cell.</summary>
    Sunk
}
