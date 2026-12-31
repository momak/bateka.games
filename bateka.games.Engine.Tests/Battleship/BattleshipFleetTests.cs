using bateka.games.Engine.Battleship;

namespace bateka.games.Engine.Tests.Battleship;

public sealed class BattleshipFleetTests
{
    [Fact]
    public void The_fleet_covers_seventeen_cells() =>
        Assert.Equal(BattleshipRules.FleetCells, BattleshipRules.Ships.Sum(BattleshipRules.LengthOf));

    [Fact]
    public void Random_fleets_never_overlap_or_leave_the_board()
    {
        for (var seed = 0; seed < 200; seed++)
        {
            var cells = Fleets.CellsOf(BattleshipFleet.CreateRandom(new Random(seed))).ToList();

            Assert.Equal(BattleshipRules.FleetCells, cells.Distinct().Count());
            Assert.True(cells.All(BattleshipRules.IsOnBoard));
        }
    }

    [Fact]
    public void A_ship_moved_past_the_edge_is_pushed_back_on()
    {
        var fleet = Fleets.Rows();

        Assert.True(fleet.TryMove(ShipKind.Carrier, 18)); // row 1, column 8: five cells don't fit there

        Assert.Equal(15, fleet[ShipKind.Carrier].Start);
    }

    [Fact]
    public void A_ship_cant_be_moved_onto_another()
    {
        var fleet = Fleets.Rows();

        Assert.False(fleet.TryMove(ShipKind.Destroyer, 2)); // on the carrier

        Assert.Equal(80, fleet[ShipKind.Destroyer].Start);
    }

    [Fact]
    public void A_ship_may_move_over_its_own_old_spot()
    {
        var fleet = Fleets.Rows();

        Assert.True(fleet.TryMove(ShipKind.Carrier, 1));

        Assert.Equal(1, fleet[ShipKind.Carrier].Start);
    }

    [Fact]
    public void A_ship_turns_around_its_first_cell()
    {
        var fleet = Fleets.Rows();
        fleet.TryMove(ShipKind.Destroyer, 85);

        Assert.True(fleet.TryRotate(ShipKind.Destroyer));

        Assert.Equal([85, 95], fleet[ShipKind.Destroyer].Cells()!);
    }

    [Fact]
    public void A_turn_that_is_blocked_slides_to_the_nearest_free_spot()
    {
        var fleet = Fleets.Rows();

        // the cruiser (row 4) turned down column 0 would hit the submarine (row 6): one row up is free
        Assert.True(fleet.TryRotate(ShipKind.Cruiser));

        Assert.Equal([30, 40, 50], fleet[ShipKind.Cruiser].Cells()!);
    }

    [Fact]
    public void A_turn_without_any_room_is_refused()
    {
        var fleet = Fleets.Rows();

        Assert.False(fleet.TryRotate(ShipKind.Carrier)); // column 0 has no five free cells in a row

        Assert.Equal(new ShipPlacement(ShipKind.Carrier, 0, Horizontal: true), fleet[ShipKind.Carrier]);
    }

    [Fact]
    public void Moving_and_turning_at_random_keeps_every_fleet_legal()
    {
        for (var seed = 0; seed < 100; seed++)
        {
            var random = new Random(seed);
            var fleet = BattleshipFleet.CreateRandom(random);
            for (var i = 0; i < 20; i++)
            {
                var ship = BattleshipRules.Ships[random.Next(5)];
                if (random.Next(2) == 0) fleet.TryRotate(ship);
                else fleet.TryMove(ship, random.Next(BattleshipRules.CellCount));
            }

            Assert.Equal(BattleshipRules.FleetCells, Fleets.CellsOf(fleet).Distinct().Count());
        }
    }

    [Fact]
    public void A_fleet_needs_every_ship_once_without_overlap()
    {
        var ships = Fleets.Rows().Ships;

        Assert.NotNull(BattleshipFleet.From(ships));
        Assert.Null(BattleshipFleet.From(ships.Take(4)));
        Assert.Null(BattleshipFleet.From([.. ships, ships[0]]));
        Assert.Null(BattleshipFleet.From([.. ships.Take(4), new ShipPlacement(ShipKind.Destroyer, 0, false)]));
        Assert.Null(BattleshipFleet.From([.. ships.Take(4), new ShipPlacement(ShipKind.Destroyer, 99, true)]));
        Assert.Null(BattleshipFleet.From([.. ships.Take(4), new ShipPlacement((ShipKind)9, 90, true)]));
        Assert.Null(BattleshipFleet.From([.. ships.Take(4), null!]));
    }

    [Fact]
    public void Codes_describe_the_same_fleet()
    {
        for (var seed = 0; seed < 50; seed++)
        {
            var fleet = BattleshipFleet.CreateRandom(new Random(seed));

            Assert.Equal(fleet.Ships, BattleshipFleet.FromCodes(fleet.ToCodes())!.Ships);
        }

        Assert.Null(BattleshipFleet.FromCodes([0, 1, 2]));
        Assert.Null(BattleshipFleet.FromCodes([0, 0, 0, 0, 0]));
        Assert.Null(BattleshipFleet.FromCodes([-5, 20, 40, 60, 80]));
        Assert.Null(BattleshipFleet.FromCodes([200, 20, 40, 60, 80]));
    }
}
