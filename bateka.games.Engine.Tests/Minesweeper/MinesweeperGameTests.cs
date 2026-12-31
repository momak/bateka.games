using bateka.games.Engine.Minesweeper;

namespace bateka.games.Engine.Tests.Minesweeper;

public sealed class MinesweeperGameTests
{
    [Theory]
    [InlineData(Difficulty.Easy)]
    [InlineData(Difficulty.Medium)]
    [InlineData(Difficulty.Hard)]
    public void The_first_dig_is_safe_and_opens_an_area(Difficulty difficulty)
    {
        var cells = MinesweeperRules.SetupFor(difficulty).CellCount;
        for (var seed = 0; seed < cells; seed++)
        {
            var game = Started(difficulty, seed);

            Assert.True(game.Dig(seed));

            Assert.NotEqual(MinesweeperStatus.Lost, game.Status);
            Assert.Equal(new MinesweeperCell(MinesweeperCellState.Open, 0), game.Cells()[seed]);
        }
    }

    [Theory]
    [InlineData(Difficulty.Easy)]
    [InlineData(Difficulty.Medium)]
    [InlineData(Difficulty.Hard)]
    public void The_board_hides_exactly_its_mines(Difficulty difficulty)
    {
        for (var seed = 0; seed < 50; seed++)
        {
            Assert.Equal(MinesweeperRules.SetupFor(difficulty).Mines, MinesOf(difficulty, seed).Count);
        }
    }

    [Fact]
    public void Numbers_count_the_mines_around()
    {
        var mines = MinesOf(Difficulty.Hard, seed: 3);
        var game = WonGame(Difficulty.Hard, seed: 3);
        var cells = game.Cells();

        for (var cell = 0; cell < cells.Count; cell++)
        {
            if (mines.Contains(cell)) continue;
            Assert.Equal(MinesweeperRules.Neighbours(game.Setup, cell).Count(mines.Contains), cells[cell].MinesAround);
        }
    }

    [Fact]
    public void Opening_every_safe_cell_wins_and_flags_the_mines()
    {
        var game = WonGame(Difficulty.Medium, seed: 1);

        Assert.Equal(MinesweeperStatus.Won, game.Status);
        Assert.Equal(0, game.MinesLeft);
        Assert.Equal(game.Setup.Mines, game.Cells().Count(c => c.State == MinesweeperCellState.Flagged));
        Assert.False(game.Dig(0));
        Assert.False(game.ToggleFlag(0));
    }

    [Fact]
    public void Digging_a_mine_loses_and_shows_the_mines_and_wrong_flags()
    {
        var mines = MinesOf(Difficulty.Easy, seed: 5);
        var game = Started(Difficulty.Easy, seed: 5);
        game.Dig(0);
        var safe = Covered(game).First(cell => !mines.Contains(cell));
        game.ToggleFlag(safe);
        game.ToggleFlag(mines[0]);

        game.Dig(mines[1]);

        var cells = game.Cells();
        Assert.Equal(MinesweeperStatus.Lost, game.Status);
        Assert.Equal(MinesweeperCellState.WrongFlag, cells[safe].State);
        Assert.Equal(MinesweeperCellState.Flagged, cells[mines[0]].State);
        Assert.Equal(MinesweeperCellState.Exploded, cells[mines[1]].State);
        Assert.Equal(MinesweeperCellState.Mine, cells[mines[2]].State);
    }

    [Fact]
    public void A_flagged_cell_cannot_be_dug_until_the_flag_is_off()
    {
        var game = Started(Difficulty.Easy, seed: 1);

        Assert.True(game.ToggleFlag(5));
        Assert.Equal(9, game.MinesLeft);
        Assert.False(game.Dig(5));

        Assert.True(game.ToggleFlag(5));
        Assert.True(game.Dig(5));
        Assert.False(game.ToggleFlag(5)); // open now
    }

    [Fact]
    public void Digging_an_open_number_opens_around_it_once_its_mines_are_flagged()
    {
        var mines = MinesOf(Difficulty.Easy, seed: 2);
        var game = Started(Difficulty.Easy, seed: 2);
        game.Dig(0);
        var cells = game.Cells();
        // an open number with something safe still covered next to it
        var number = Enumerable.Range(0, cells.Count).First(cell =>
            cells[cell] is { State: MinesweeperCellState.Open, MinesAround: > 0 }
            && Around(game, cell).Any(n => cells[n].State == MinesweeperCellState.Covered && !mines.Contains(n)));

        Assert.False(game.Dig(number)); // no flags yet

        foreach (var mine in Around(game, number).Where(mines.Contains)) game.ToggleFlag(mine);
        Assert.True(game.Dig(number));

        Assert.NotEqual(MinesweeperStatus.Lost, game.Status);
        Assert.True(Around(game, number).Where(n => !mines.Contains(n)).All(n => game.Cells()[n].State == MinesweeperCellState.Open));
    }

    [Fact]
    public void Nothing_leaks_while_playing()
    {
        var game = Started(Difficulty.Hard, seed: 4);
        game.Dig(0);

        Assert.True(game.Cells().Where(c => c.State != MinesweeperCellState.Open)
            .All(c => c == new MinesweeperCell(MinesweeperCellState.Covered, 0)));
    }

    [Fact]
    public void Cells_off_the_board_are_ignored()
    {
        var game = Started(Difficulty.Easy, seed: 1);

        Assert.False(game.Dig(-1));
        Assert.False(game.Dig(64));
        Assert.False(game.ToggleFlag(64));
        Assert.Equal(MinesweeperStatus.Ready, game.Status);
    }

    [Fact]
    public void Neighbours_stop_at_the_edges()
    {
        var setup = MinesweeperRules.SetupFor(Difficulty.Easy);

        Assert.Equal([1, 8, 9], MinesweeperRules.Neighbours(setup, 0));
        Assert.Equal([6, 14, 15], MinesweeperRules.Neighbours(setup, 7));
        Assert.Equal(8, MinesweeperRules.Neighbours(setup, 9).Count());
    }

    private static MinesweeperGame Started(Difficulty difficulty, int seed)
    {
        var game = new MinesweeperGame(new Random(seed));
        game.Start(difficulty);
        return game;
    }

    /// <summary>Where the mines are after a first dig at 0: the same seed, with that board lost on purpose.</summary>
    private static List<int> MinesOf(Difficulty difficulty, int seed)
    {
        for (var guess = 1; ; guess++)
        {
            var game = Started(difficulty, seed);
            game.Dig(0);
            game.Dig(guess);
            if (game.Status != MinesweeperStatus.Lost) continue;

            var cells = game.Cells();
            return Enumerable.Range(0, cells.Count)
                .Where(cell => cells[cell].State is MinesweeperCellState.Mine or MinesweeperCellState.Exploded)
                .ToList();
        }
    }

    private static MinesweeperGame WonGame(Difficulty difficulty, int seed)
    {
        var mines = MinesOf(difficulty, seed);
        var game = Started(difficulty, seed);
        game.Dig(0);
        foreach (var cell in Covered(game).Where(cell => !mines.Contains(cell))) game.Dig(cell);
        return game;
    }

    private static List<int> Covered(MinesweeperGame game)
    {
        var cells = game.Cells();
        return Enumerable.Range(0, cells.Count).Where(cell => cells[cell].State == MinesweeperCellState.Covered).ToList();
    }

    private static IEnumerable<int> Around(MinesweeperGame game, int cell) => MinesweeperRules.Neighbours(game.Setup, cell);
}
