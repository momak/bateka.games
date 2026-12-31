using bateka.games.Engine.Battleship;

namespace bateka.games.Shared.Contracts.Matches;

/// <summary>Battleship: where your five ships lie. Once per match.</summary>
public sealed class PlaceFleetRequest
{
    public IReadOnlyList<ShipPlacement> Ships { get; init; } = [];
}
