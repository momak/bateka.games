using bateka.games.Shared.Contracts.Games;
using bateka.games.Shared.Contracts.Matches;

namespace bateka.games.Domain.Entities;

/// <summary>
/// An online match between two signed-in users. Only the moves (and Battleship's fleets) are stored; the board is worked out
/// from them (MatchRules), so the stored state can't disagree with the rules. Not a GameResult:
/// online matches don't count on the boards against the computer.
/// </summary>
public class Match
{
    /// <summary>Also the invite: the link is /match/{Id}.</summary>
    public Guid Id { get; set; }

    public GameKind Game { get; set; }

    /// <summary>Dots and Boxes: boxes per side (3, 4 or 5). Null for the other games.</summary>
    public int? BoardSize { get; set; }

    public MatchStatus Status { get; set; }

    /// <summary>User id from Bateka.BFF (X-Bateka-User-Id) of whoever created the invite.</summary>
    public string CreatorId { get; set; } = string.Empty;

    /// <summary>Who joined; null while waiting.</summary>
    public string? OpponentId { get; set; }

    /// <summary>
    /// The only user who may join (a direct invite or a rematch); null = anyone with the link.
    /// They see it in "Your matches" and get a pop-up.
    /// </summary>
    public string? InvitedId { get; set; }

    /// <summary>X / Red / blue — picked at random when the opponent joins.</summary>
    public string? FirstPlayerId { get; set; }

    /// <summary>
    /// Battleship: the creator's ships (<c>BattleshipFleet.ToCodes</c>); null until placed. Secret:
    /// only ever sent to the creator, or to both once the match is over.
    /// </summary>
    public List<int>? CreatorFleet { get; set; }

    /// <summary>Battleship: the opponent's ships, just as secret.</summary>
    public List<int>? OpponentFleet { get; set; }

    /// <summary>Every move in order. Replace the list when adding one (EF compares lists by value).</summary>
    public List<int> Moves { get; set; } = [];

    public int MoveSeconds { get; set; }

    /// <summary>When the player to move (or whoever has no fleet yet) runs out of time; null unless playing or placing.</summary>
    public DateTime? MoveDeadline { get; set; }

    public string? WinnerId { get; set; }

    /// <summary>The rematch offered after this match ended (one per match).</summary>
    public Guid? RematchId { get; set; }
    public MatchEndReason? EndReason { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? FinishedAt { get; set; }

    /// <summary>Postgres xmin: two moves saved at the same moment → the second one fails instead of overwriting.</summary>
    public uint Version { get; set; }
}
