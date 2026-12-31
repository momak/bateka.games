namespace bateka.games.Shared.Contracts.Matches;

public enum MatchStatus
{
    /// <summary>Created, the invite link is out, nobody has joined yet.</summary>
    Waiting,

    /// <summary>Battleship only: both players joined and are placing their fleets.</summary>
    Placing,

    Playing,

    /// <summary>Someone won, it's a draw, someone resigned or ran out of time.</summary>
    Finished,

    /// <summary>Never played: withdrawn or called off, the invite expired, or nobody placed a fleet.</summary>
    Cancelled
}
