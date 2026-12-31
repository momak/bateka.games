using bateka.games.Engine.Battleship;
using Microsoft.AspNetCore.Components;

namespace bateka.games.Components.Battleship;

/// <summary>Which ships of a sea are still afloat. Both players may know that: a sinking is announced.</summary>
public partial class FleetStatus
{
    [Parameter, EditorRequired] public BattleshipSea Sea { get; set; } = default!;

    [Parameter, EditorRequired] public string Label { get; set; } = string.Empty;
}
