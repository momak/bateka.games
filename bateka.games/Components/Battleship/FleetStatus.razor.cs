using bateka.games.Engine.Battleship;
using Microsoft.AspNetCore.Components;

namespace bateka.games.Components.Battleship;

/// <summary>Which ships of a fleet are still afloat. Both players may know that: a sinking is announced.</summary>
public partial class FleetStatus
{
    [Parameter, EditorRequired] public IReadOnlyCollection<ShipKind> Sunk { get; set; } = [];

    [Parameter, EditorRequired] public string Label { get; set; } = string.Empty;
}
