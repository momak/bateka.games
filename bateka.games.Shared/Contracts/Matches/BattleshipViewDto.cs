using bateka.games.Engine.Battleship;

namespace bateka.games.Shared.Contracts.Matches;

/// <summary>
/// A Battleship match as one player may see it. Unlike the rest of <see cref="MatchDto"/> it differs
/// per player: the server never sends where the other fleet's unsunk ships are before the end.
/// </summary>
public sealed record BattleshipViewDto
{
    /// <summary>Your ships; null until you placed them.</summary>
    public IReadOnlyList<ShipPlacement>? YourShips { get; init; }

    public bool OpponentPlaced { get; init; }

    /// <summary>The opponent's shots at you, cell by cell; null until both fleets are placed.</summary>
    public IReadOnlyList<SeaCell>? YourSea { get; init; }

    /// <summary>Your shots at the opponent, cell by cell; null until both fleets are placed.</summary>
    public IReadOnlyList<SeaCell>? OpponentSea { get; init; }

    /// <summary>The opponent's ships you sank — and all of them once the match is over.</summary>
    public IReadOnlyList<ShipPlacement> OpponentShips { get; init; } = [];

    public BattleshipShot? LastShot { get; init; }
}
