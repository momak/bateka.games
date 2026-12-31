using bateka.games.Shared.Contracts.Games;

namespace bateka.games.Shared.Contracts.Matches;

/// <summary>
/// A match as its players (and, while it's waiting, anyone with the link) see it. Everything but
/// <see cref="Battleship"/> is the same for both, so it has no "you": the client compares the names
/// with its own user. The board itself is <see cref="Moves"/> replayed with <c>MatchRules</c> —
/// except in Battleship, where only the server knows both fleets.
/// </summary>
public sealed record MatchDto
{
    public Guid Id { get; init; }
    public GameKind Game { get; init; }

    /// <summary>Dots and Boxes: boxes per side. Null for the other games.</summary>
    public int? BoardSize { get; init; }

    public MatchStatus Status { get; init; }

    /// <summary>Who sent the invite.</summary>
    public string Creator { get; init; } = string.Empty;

    /// <summary>Who joined; null while waiting.</summary>
    public string? Opponent { get; init; }

    /// <summary>The only player who may join (a direct invite or a rematch); null = anyone with the link.</summary>
    public string? Invited { get; init; }

    /// <summary>Who moves first (X / Red / blue), picked at random when the opponent joins.</summary>
    public string? FirstPlayer { get; init; }

    /// <summary>Whose turn it is; null unless playing.</summary>
    public string? PlayerToMove { get; init; }

    /// <summary>Battleship, for the player this was sent to; null for the other games and before the fleets.</summary>
    public BattleshipViewDto? Battleship { get; init; }

    /// <summary>Every move so far, in order: a square (0–8), a column (0–6), a line (Dots and Boxes) or a cell (Battleship).</summary>
    public IReadOnlyList<int> Moves { get; init; } = [];

    /// <summary>Time for each move (one of <c>MatchLimits.MoveSecondsOptions</c>).</summary>
    public int MoveSeconds { get; init; }

    /// <summary>When the player to move runs out of time (UTC); null unless playing
    /// (or placing fleets: then it counts for both).</summary>
    public DateTime? MoveDeadline { get; init; }

    public string? Winner { get; init; }
    public MatchEndReason? EndReason { get; init; }

    /// <summary>The rematch someone offered after this match; null until then.</summary>
    public Guid? RematchId { get; init; }

    public DateTime CreatedAt { get; init; }
    public DateTime? StartedAt { get; init; }
    public DateTime? FinishedAt { get; init; }
}
