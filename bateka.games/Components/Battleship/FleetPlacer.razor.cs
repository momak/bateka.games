using bateka.games.Engine.Battleship;
using Microsoft.AspNetCore.Components;

namespace bateka.games.Components.Battleship;

/// <summary>Lets the player move and turn the ships of <see cref="Fleet"/>, which it changes in place.</summary>
public partial class FleetPlacer
{
    private const string Help = "Tap a ship to pick it up, then tap where it should go. Tap it again to turn it.";
    private const string NoRoomToTurn = "No room to turn it there — move it first.";
    private const string InTheWay = "Another ship is in the way.";

    /// <summary>The layout being edited; the page keeps it.</summary>
    [Parameter, EditorRequired] public BattleshipFleet Fleet { get; set; } = default!;

    [Parameter] public bool Disabled { get; set; }

    private ShipKind? _selected;

    /// <summary>Why the last tap did nothing; null shows the help text.</summary>
    private string? _hint;

    /// <summary>On a ship: pick it up, or turn it when it's already picked. On water: move the picked ship there.</summary>
    private void OnCell(int cell)
    {
        _hint = null;

        if (Fleet.ShipAt(cell) is { } ship && ship != _selected)
        {
            _selected = ship;
        }
        else if (_selected is { } selected)
        {
            if (Fleet.ShipAt(cell) == selected) RotateSelected();
            else if (!Fleet.TryMove(selected, cell)) _hint = InTheWay;
        }
    }

    private void RotateSelected()
    {
        if (_selected is not { } ship) return;

        _hint = Fleet.TryRotate(ship) ? null : NoRoomToTurn;
    }

    private void Shuffle()
    {
        Fleet.Shuffle(Random.Shared);
        _selected = null;
        _hint = null;
    }
}
