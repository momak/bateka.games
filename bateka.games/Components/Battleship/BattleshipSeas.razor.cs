using bateka.games.Engine.Battleship;
using Microsoft.AspNetCore.Components;

namespace bateka.games.Components.Battleship;

/// <summary>Draws a Battleship game as one player sees it, against the computer or online.</summary>
public partial class BattleshipSeas
{
    [Parameter, EditorRequired] public IReadOnlyList<SeaCell> EnemyCells { get; set; } = [];

    /// <summary>Only the enemy ships you may see: the sunk ones, and all of them after the game.</summary>
    [Parameter, EditorRequired] public IReadOnlyList<ShipPlacement> EnemyShips { get; set; } = [];

    [Parameter, EditorRequired] public IReadOnlyList<SeaCell> YourCells { get; set; } = [];

    [Parameter, EditorRequired] public IReadOnlyList<ShipPlacement> YourShips { get; set; } = [];

    [Parameter] public BattleshipShot? LastShot { get; set; }

    [Parameter] public bool CanFire { get; set; }

    [Parameter] public EventCallback<int> OnFire { get; set; }

    private int YourShots => EnemyCells.Count(cell => cell != SeaCell.Unknown);

    private int LastCellOf(BattleshipPlayer player) => LastShot is { } shot && shot.By == player ? shot.Cell : -1;

    private static IReadOnlyCollection<ShipKind> SunkIn(IReadOnlyList<SeaCell> cells, IReadOnlyList<ShipPlacement> ships) =>
        ships.Where(ship => cells[ship.Start] == SeaCell.Sunk).Select(ship => ship.Ship).ToList();
}
