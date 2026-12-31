namespace bateka.games.Engine.Battleship;

/// <summary>What the player shooting at a sea knows about one of its cells.</summary>
public enum SeaCell
{
    /// <summary>Not shot at yet — may hide a ship.</summary>
    Unknown,

    Miss,

    /// <summary>A ship that is still afloat.</summary>
    Hit,

    /// <summary>Part of a ship that went down.</summary>
    Sunk
}
