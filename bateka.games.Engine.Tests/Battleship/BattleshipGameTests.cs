using bateka.games.Engine.Battleship;

namespace bateka.games.Engine.Tests.Battleship;

public sealed class BattleshipGameTests
{
    private static BattleshipGame Started(int seed = 1, Difficulty difficulty = Difficulty.Medium)
    {
        var random = new Random(seed);
        var game = new BattleshipGame(new BattleshipAi(random), random);
        game.Start(Fleets.Rows(), difficulty);
        return game;
    }

    private static int Water(BattleshipSea sea) =>
        Enumerable.Range(0, BattleshipRules.CellCount).First(cell => sea.CanFire(cell) && sea.Fleet.ShipAt(cell) is null);

    [Fact]
    public void A_hit_means_you_shoot_again()
    {
        var game = Started();
        var target = Fleets.CellsOf(game.EnemySea.Fleet).First();

        Assert.True(game.Fire(target));

        Assert.False(game.IsAiTurn);
        Assert.Equal(ShotOutcome.Hit, game.LastShot!.Outcome);
    }

    [Fact]
    public void A_miss_passes_the_turn()
    {
        var game = Started();

        Assert.True(game.Fire(Water(game.EnemySea)));

        Assert.True(game.IsAiTurn);
        Assert.False(game.Fire(Water(game.EnemySea)));
        Assert.True(game.AiFire());
        Assert.Equal(BattleshipPlayer.Opponent, game.LastShot!.By);
    }

    [Fact]
    public void Sinking_the_last_ship_wins()
    {
        var game = Started();

        foreach (var cell in Fleets.CellsOf(game.EnemySea.Fleet)) Assert.True(game.Fire(cell));

        Assert.Equal(BattleshipPlayer.You, game.Winner);
        Assert.Equal(BattleshipRules.FleetCells, game.YourShots);
        Assert.Equal(ShipKind.Destroyer, game.LastShot!.Sunk);
        Assert.False(game.AiFire());
        Assert.DoesNotContain(Enumerable.Range(0, BattleshipRules.CellCount), cell => game.Fire(cell));
    }

    [Fact]
    public void Changing_your_layout_later_doesnt_move_the_ships_in_play()
    {
        var fleet = Fleets.Rows();
        var random = new Random(1);
        var game = new BattleshipGame(new BattleshipAi(random), random);
        game.Start(fleet, Difficulty.Easy);

        fleet.TryMove(ShipKind.Destroyer, 97);

        Assert.Equal(80, game.YourSea.Fleet[ShipKind.Destroyer].Start);
    }

    [Theory]
    [InlineData(Difficulty.Easy)]
    [InlineData(Difficulty.Medium)]
    [InlineData(Difficulty.Hard)]
    public void A_whole_game_always_ends_with_a_winner(Difficulty difficulty)
    {
        for (var seed = 0; seed < 20; seed++)
        {
            var game = Started(seed, difficulty);
            var random = new Random(seed);
            while (!game.IsOver)
            {
                if (game.IsAiTurn)
                {
                    Assert.True(game.AiFire());
                    continue;
                }

                var untried = Enumerable.Range(0, BattleshipRules.CellCount).Where(game.EnemySea.CanFire).ToList();
                Assert.True(game.Fire(untried[random.Next(untried.Count)]));
            }

            Assert.True(game.Winner == BattleshipPlayer.You ? game.EnemySea.AllSunk : game.YourSea.AllSunk);
        }
    }
}
