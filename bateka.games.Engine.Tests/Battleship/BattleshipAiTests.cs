using bateka.games.Engine.Battleship;

namespace bateka.games.Engine.Tests.Battleship;

public sealed class BattleshipAiTests
{
    private static SeaCell[] Sea(params (int Cell, SeaCell State)[] known)
    {
        var sea = new SeaCell[BattleshipRules.CellCount];
        foreach (var (cell, state) in known) sea[cell] = state;
        return sea;
    }

    private static double AverageShots(Difficulty difficulty, int games)
    {
        var shots = 0;
        for (var seed = 0; seed < games; seed++)
        {
            var random = new Random(seed);
            var ai = new BattleshipAi(random);
            var sea = new BattleshipSea(BattleshipFleet.CreateRandom(random));
            while (!sea.AllSunk)
            {
                var outcome = sea.Fire(ai.ChooseCell(sea.Cells(), sea.Afloat, difficulty));
                Assert.NotEqual(ShotOutcome.NotAllowed, outcome);
            }

            shots += sea.ShotsFired;
        }

        return (double)shots / games;
    }

    [Theory]
    [InlineData(Difficulty.Medium)]
    [InlineData(Difficulty.Hard)]
    public void After_a_hit_it_shoots_next_to_it(Difficulty difficulty)
    {
        for (var seed = 0; seed < 30; seed++)
        {
            var cell = new BattleshipAi(new Random(seed)).ChooseCell(Sea((44, SeaCell.Hit)), BattleshipRules.Ships, difficulty);

            Assert.True(BattleshipRules.Neighbours(44).Contains(cell), $"seed {seed}: {cell}");
        }
    }

    [Theory]
    [InlineData(Difficulty.Medium)]
    [InlineData(Difficulty.Hard)]
    public void Two_hits_in_a_row_are_followed_along_the_line(Difficulty difficulty)
    {
        for (var seed = 0; seed < 30; seed++)
        {
            var sea = Sea((44, SeaCell.Hit), (45, SeaCell.Hit));
            var cell = new BattleshipAi(new Random(seed)).ChooseCell(sea, BattleshipRules.Ships, difficulty);

            Assert.True(cell is 43 or 46, $"seed {seed}: {cell}");
        }
    }

    [Fact]
    public void A_line_at_the_edge_doesnt_wrap_to_the_next_row()
    {
        // 38, 39 end row 3; cell 40 starts row 4 and isn't next to them
        for (var seed = 0; seed < 30; seed++)
        {
            var sea = Sea((38, SeaCell.Hit), (39, SeaCell.Hit));

            Assert.Equal(37, new BattleshipAi(new Random(seed)).ChooseCell(sea, BattleshipRules.Ships, Difficulty.Medium));
        }
    }

    [Fact]
    public void Hard_skips_gaps_too_small_for_the_ships_left()
    {
        // cell 0 is boxed in: no ship can lie there
        var sea = Sea((1, SeaCell.Miss), (10, SeaCell.Miss));
        for (var seed = 0; seed < 30; seed++)
        {
            Assert.NotEqual(0, new BattleshipAi(new Random(seed)).ChooseCell(sea, BattleshipRules.Ships, Difficulty.Hard));
        }
    }

    [Fact]
    public void Returns_minus_one_when_every_cell_was_tried()
    {
        var sea = Enumerable.Repeat(SeaCell.Miss, BattleshipRules.CellCount).ToArray();

        Assert.Equal(-1, new BattleshipAi(new Random(1)).ChooseCell(sea, [], Difficulty.Hard));
    }

    [Fact]
    public void Each_level_needs_clearly_fewer_shots_than_the_one_below()
    {
        var easy = AverageShots(Difficulty.Easy, 100);
        var medium = AverageShots(Difficulty.Medium, 100);
        var hard = AverageShots(Difficulty.Hard, 100);

        Assert.True(medium < easy - 15, $"Easy {easy}, Medium {medium}, Hard {hard}");
        Assert.True(hard < medium - 10, $"Easy {easy}, Medium {medium}, Hard {hard}");
    }
}
