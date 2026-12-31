namespace bateka.games.Shared.Contracts.Matches;

/// <summary>How a match ended. Null while it's still waiting or being played.</summary>
public enum MatchEndReason
{
    Won,
    Draw,
    Resigned,

    /// <summary>The player to move (or the only one without a fleet) let the clock run out, and lost.</summary>
    TimedOut,

    /// <summary>The creator took the invite back, or a player left while the fleets were being placed.</summary>
    Withdrawn,

    /// <summary>Nobody joined in time.</summary>
    InviteExpired,

    /// <summary>Battleship: neither player placed a fleet in time.</summary>
    FleetsNotPlaced
}
