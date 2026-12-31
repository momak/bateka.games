namespace bateka.games.Engine.Battleship;

/// <summary>
/// One player's sea: their fleet and the shots fired at it. <see cref="Cells"/> is all the other
/// player may know — it never shows a ship that hasn't been hit.
/// </summary>
public sealed class BattleshipSea(BattleshipFleet fleet)
{
    private readonly bool[] _shots = new bool[BattleshipRules.CellCount];

    public BattleshipFleet Fleet { get; } = fleet.Copy();

    public int ShotsFired { get; private set; }

    public bool AllSunk => Afloat.Count == 0;

    public IReadOnlyList<ShipKind> Afloat => BattleshipRules.Ships.Where(ship => !IsSunk(ship)).ToList();

    public bool IsSunk(ShipKind ship) => Fleet[ship].Cells()!.All(cell => _shots[cell]);

    public bool CanFire(int cell) => BattleshipRules.IsOnBoard(cell) && !_shots[cell] && !AllSunk;

    public ShotOutcome Fire(int cell)
    {
        if (!CanFire(cell)) return ShotOutcome.NotAllowed;

        _shots[cell] = true;
        ShotsFired++;

        if (Fleet.ShipAt(cell) is not { } ship) return ShotOutcome.Miss;
        return IsSunk(ship) ? ShotOutcome.Sunk : ShotOutcome.Hit;
    }

    /// <summary>The whole sea as the shooter sees it, row by row.</summary>
    public IReadOnlyList<SeaCell> Cells()
    {
        var cells = new SeaCell[BattleshipRules.CellCount];
        for (var cell = 0; cell < cells.Length; cell++)
        {
            if (_shots[cell]) cells[cell] = SeaCell.Miss;
        }

        foreach (var ship in Fleet.Ships)
        {
            var state = IsSunk(ship.Ship) ? SeaCell.Sunk : SeaCell.Hit;
            foreach (var cell in ship.Cells()!.Where(cell => _shots[cell])) cells[cell] = state;
        }

        return cells;
    }
}
