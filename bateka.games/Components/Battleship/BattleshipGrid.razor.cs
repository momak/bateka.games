using bateka.games.Engine.Battleship;
using Microsoft.AspNetCore.Components;

namespace bateka.games.Components.Battleship;

/// <summary>Draws a sea and reports taps. It knows no rules: the page decides what a tap means.</summary>
public partial class BattleshipGrid
{
    /// <summary>What was shot at, cell by cell; null while there are no shots (placing the fleet).</summary>
    [Parameter] public IReadOnlyList<SeaCell>? Cells { get; set; }

    /// <summary>The ships to draw: your own, or enemy ships that may be seen.</summary>
    [Parameter] public IReadOnlyList<ShipPlacement> Ships { get; set; } = [];

    /// <summary>The ship being placed.</summary>
    [Parameter] public ShipKind? Selected { get; set; }

    /// <summary>The newest shot at this sea (-1 for none).</summary>
    [Parameter] public int LastCell { get; set; } = -1;

    /// <summary>Only cells that weren't shot at can be tapped, and only while this is true.</summary>
    [Parameter] public bool Enabled { get; set; }

    /// <summary>Smaller, for your own sea during the game.</summary>
    [Parameter] public bool Compact { get; set; }

    [Parameter, EditorRequired] public string Label { get; set; } = string.Empty;

    [Parameter] public EventCallback<int> OnCell { get; set; }

    private bool CanTap(SeaCell state) => Enabled && state == SeaCell.Unknown;

    private string CellClass(int cell, SeaCell state)
    {
        var classes = state switch
        {
            SeaCell.Miss => "cell cell--miss",
            SeaCell.Hit => "cell cell--hit",
            SeaCell.Sunk => "cell cell--sunk",
            _ => "cell"
        };
        return cell == LastCell ? $"{classes} cell--last" : classes;
    }

    private string ShipClass(ShipPlacement ship) => ship.Ship == Selected ? "ship ship--selected" : "ship";

    /// <summary>Grid lines count from 1.</summary>
    private static string CellArea(int cell) =>
        $"grid-area: {BattleshipRules.Row(cell) + 1} / {BattleshipRules.Col(cell) + 1}";

    private static string ShipArea(ShipPlacement ship)
    {
        var (rows, cols) = ship.Horizontal ? (1, ship.Length) : (ship.Length, 1);
        return $"{CellArea(ship.Start)} / span {rows} / span {cols}";
    }
}
