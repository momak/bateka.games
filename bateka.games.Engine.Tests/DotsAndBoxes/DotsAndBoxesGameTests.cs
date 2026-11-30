using bateka.games.Engine.DotsAndBoxes;

namespace bateka.games.Engine.Tests.DotsAndBoxes;

public sealed class DotsAndBoxesGameTests
{
    private static DotsAndBoxesGame Started(int size = 3, Difficulty difficulty = Difficulty.Medium)
    {
        var game = new DotsAndBoxesGame(new DotsAndBoxesAi(new Random(3)));
        game.Start(size, difficulty);
        return game;
    }

    [Fact]
    public void You_start_and_cannot_draw_on_the_computers_turn()
    {
        var game = Started();

        Assert.Equal(DotsPlayer.One, game.CurrentPlayer);
        Assert.True(game.Draw(0));
        Assert.True(game.IsAiTurn);
        Assert.False(game.Draw(1));

        var line = game.AiMove();

        Assert.InRange(line, 0, game.Board.LineCount - 1);
        Assert.Equal(line, game.LastLine);
    }

    [Fact]
    public void A_line_already_drawn_is_refused()
    {
        var game = Started();
        game.Draw(0);
        while (game.IsAiTurn) game.AiMove();

        Assert.False(game.Draw(0));
    }

    [Theory]
    [InlineData(3, Difficulty.Easy)]
    [InlineData(4, Difficulty.Medium)]
    [InlineData(5, Difficulty.Hard)]
    public void A_whole_game_ends_with_every_box_owned(int size, Difficulty difficulty)
    {
        var game = Started(size, difficulty);
        var random = new Random(9);

        while (!game.IsOver)
        {
            if (game.IsAiTurn)
            {
                Assert.NotEqual(-1, game.AiMove());
                continue;
            }

            var empty = game.Board.EmptyLines().ToList();
            Assert.True(game.Draw(empty[random.Next(empty.Count)]));
        }

        Assert.Equal(game.Board.BoxCount, game.YourScore + game.ComputerScore);
        Assert.Equal(DotsAndBoxesRules.ResultFor(game.YourScore, game.ComputerScore), game.Result);
        Assert.Equal(-1, game.AiMove());
    }

    [Theory]
    [InlineData(5, 4, DotsAndBoxesResult.OneWins)]
    [InlineData(4, 5, DotsAndBoxesResult.TwoWins)]
    [InlineData(8, 8, DotsAndBoxesResult.Draw)]
    public void The_score_decides(int one, int two, DotsAndBoxesResult result) =>
        Assert.Equal(result, DotsAndBoxesRules.ResultFor(one, two));
}
