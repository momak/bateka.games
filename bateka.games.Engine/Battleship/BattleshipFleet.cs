namespace bateka.games.Engine.Battleship;

/// <summary>
/// All five ships, always in a legal position: it starts from a random layout, and a move or a turn
/// that would overlap another ship is refused. So a fleet can be used at any moment.
/// </summary>
public sealed class BattleshipFleet
{
    private readonly Dictionary<ShipKind, ShipPlacement> _ships;

    private BattleshipFleet(Dictionary<ShipKind, ShipPlacement> ships) => _ships = ships;

    public IReadOnlyList<ShipPlacement> Ships => BattleshipRules.Ships.Select(ship => _ships[ship]).ToList();

    public ShipPlacement this[ShipKind ship] => _ships[ship];

    /// <summary>Every legal spot is equally likely for each ship, longest ship first.</summary>
    public static BattleshipFleet CreateRandom(Random random)
    {
        var fleet = new BattleshipFleet([]);
        foreach (var ship in BattleshipRules.Ships)
        {
            // there is always room: the ships before it cover at most 15 cells
            var spots = AllPlacements(ship).Where(fleet.Fits).ToList();
            fleet._ships[ship] = spots[random.Next(spots.Count)];
        }

        return fleet;
    }

    /// <summary>The fleet with exactly these ships, or null when one is missing, off the board or overlapping.</summary>
    public static BattleshipFleet? From(IEnumerable<ShipPlacement> ships)
    {
        var fleet = new BattleshipFleet([]);
        foreach (var ship in ships)
        {
            if (fleet._ships.ContainsKey(ship.Ship) || !fleet.Fits(ship)) return null;
            fleet._ships[ship.Ship] = ship;
        }

        return fleet._ships.Count == BattleshipRules.Ships.Count ? fleet : null;
    }

    /// <summary>The ship on a cell, or null for water.</summary>
    public ShipKind? ShipAt(int cell)
    {
        foreach (var ship in _ships.Values)
        {
            if (ship.Cells()!.Contains(cell)) return ship.Ship;
        }

        return null;
    }

    /// <summary>
    /// Moves a ship so it starts at <paramref name="cell"/>, pushed back onto the board when it would
    /// stick out. False (and nothing changes) when another ship is in the way.
    /// </summary>
    public bool TryMove(ShipKind ship, int cell) =>
        BattleshipRules.IsOnBoard(cell) && TryPlace(PushedOntoBoard(_ships[ship] with { Start = cell }));

    /// <summary>
    /// Turns a ship around its first cell. When another ship is in the way it slides along its new
    /// direction to the nearest free spot; false when there is none.
    /// </summary>
    public bool TryRotate(ShipKind ship)
    {
        var turned = PushedOntoBoard(_ships[ship] with { Horizontal = !_ships[ship].Horizontal });

        var nearest = AllPlacements(ship)
            .Where(spot => spot.Horizontal == turned.Horizontal
                           && (turned.Horizontal
                               ? BattleshipRules.Row(spot.Start) == BattleshipRules.Row(turned.Start)
                               : BattleshipRules.Col(spot.Start) == BattleshipRules.Col(turned.Start)))
            .Where(Fits)
            .MinBy(spot => Math.Abs(spot.Start - turned.Start));

        return nearest is not null && TryPlace(nearest);
    }

    public BattleshipFleet Copy() => new(new Dictionary<ShipKind, ShipPlacement>(_ships));

    private bool TryPlace(ShipPlacement ship)
    {
        if (!Fits(ship)) return false;

        _ships[ship.Ship] = ship;
        return true;
    }

    /// <summary>On the board and clear of every other ship (its own old spot doesn't count).</summary>
    private bool Fits(ShipPlacement ship) =>
        ship.Cells() is { } cells && cells.All(cell => ShipAt(cell) is not { } other || other == ship.Ship);

    private static ShipPlacement PushedOntoBoard(ShipPlacement ship)
    {
        var last = BattleshipRules.Size - ship.Length;
        var row = BattleshipRules.Row(ship.Start);
        var col = BattleshipRules.Col(ship.Start);
        return ship with
        {
            Start = ship.Horizontal
                ? BattleshipRules.Cell(row, Math.Min(col, last))
                : BattleshipRules.Cell(Math.Min(row, last), col)
        };
    }

    private static IEnumerable<ShipPlacement> AllPlacements(ShipKind ship) =>
        from horizontal in new[] { true, false }
        from start in Enumerable.Range(0, BattleshipRules.CellCount)
        let placement = new ShipPlacement(ship, start, horizontal)
        where placement.Cells() is not null
        select placement;
}
