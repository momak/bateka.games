using bateka.games.Engine.Battleship;

namespace bateka.games.Engine.Tests.Battleship;

public sealed class BattleshipSeaTests
{
    private readonly BattleshipSea _sea = new(Fleets.Rows());

    [Fact]
    public void Shots_miss_hit_and_sink()
    {
        Assert.Equal(ShotOutcome.Miss, _sea.Fire(99));
        Assert.Equal(ShotOutcome.Hit, _sea.Fire(80));
        Assert.Equal(SeaCell.Hit, _sea.Cells()[80]);

        Assert.Equal(ShotOutcome.Sunk, _sea.Fire(81));

        Assert.Equal(SeaCell.Sunk, _sea.Cells()[80]);
        Assert.Equal(SeaCell.Sunk, _sea.Cells()[81]);
        Assert.Equal(SeaCell.Miss, _sea.Cells()[99]);
        Assert.DoesNotContain(ShipKind.Destroyer, _sea.Afloat);
        Assert.Equal(3, _sea.ShotsFired);
    }

    [Theory]
    [InlineData(99)]
    [InlineData(-1)]
    [InlineData(100)]
    public void A_repeated_or_off_board_shot_doesnt_count(int cell)
    {
        _sea.Fire(99);

        Assert.Equal(ShotOutcome.NotAllowed, _sea.Fire(cell));
        Assert.Equal(1, _sea.ShotsFired);
    }

    [Fact]
    public void The_shooters_view_never_shows_an_unhit_ship() =>
        Assert.True(_sea.Cells().All(cell => cell == SeaCell.Unknown));

    [Fact]
    public void All_ships_down_ends_it()
    {
        foreach (var cell in Fleets.CellsOf(_sea.Fleet)) _sea.Fire(cell);

        Assert.True(_sea.AllSunk);
        Assert.Equal(ShotOutcome.NotAllowed, _sea.Fire(99));
    }
}
