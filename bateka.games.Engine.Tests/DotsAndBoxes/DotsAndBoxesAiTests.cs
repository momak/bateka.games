using bateka.games.Engine.DotsAndBoxes;
using bateka.games.Engine.Tests.TestDoubles;

namespace bateka.games.Engine.Tests.DotsAndBoxes;

public sealed class DotsAndBoxesAiTests
{
    /// <summary>A 3×3 board with every line drawn except <paramref name="empty"/>.</summary>
    private static DotsAndBoxesBoard AllBut(params int[] empty)
    {
        var board = new DotsAndBoxesBoard(3);
        foreach (var line in Enumerable.Range(0, board.LineCount).Except(empty)) board.Draw(line, DotsPlayer.One);
        return board;
    }

    // Box 0 is on offer (only line 13 left), box 1 behind it ends on the top edge (line 1),
    // and boxes 2-5-4-3-6-7-8 form one long chain of 7.
    private static readonly int[] TwoOnOfferAndLongChain = [13, 1, 2, 5, 18, 17, 6, 21, 22, 11];

    [Theory]
    [InlineData(Difficulty.Medium)]
    [InlineData(Difficulty.Hard)]
    public void Never_gives_a_box_away_while_a_safe_line_is_left(Difficulty difficulty)
    {
        for (var seed = 0; seed < 30; seed++)
        {
            var random = new Random(seed);
            var board = new DotsAndBoxesBoard(5);
            var ai = new DotsAndBoxesAi(random);

            // a few random safe lines first
            for (var i = 0; i < 15; i++)
            {
                var safe = board.EmptyLines().Where(board.IsSafe).ToList();
                if (safe.Count == 0) break;
                board.Draw(safe[random.Next(safe.Count)], DotsPlayer.One);
            }

            if (!board.EmptyLines().Any(board.IsSafe)) continue;

            var line = ai.ChooseLine(board, DotsPlayer.Two, difficulty);
            Assert.True(board.IsSafe(line), $"seed {seed}: line {line} gives a box away");
        }
    }

    [Theory]
    [InlineData(Difficulty.Medium)]
    [InlineData(Difficulty.Hard)]
    public void Takes_a_box_on_offer_while_safe_lines_remain(Difficulty difficulty)
    {
        var board = new DotsAndBoxesBoard(5);
        board.Draw(0, DotsPlayer.One);
        board.Draw(5, DotsPlayer.One);
        board.Draw(30, DotsPlayer.One); // box 0 now has top, bottom and left → 31 closes it

        var line = new DotsAndBoxesAi(new Random(1)).ChooseLine(board, DotsPlayer.Two, difficulty);

        Assert.Equal(31, line);
    }

    [Fact]
    public void Hard_hands_back_the_last_two_boxes_when_a_long_chain_comes_next()
    {
        var board = AllBut(TwoOnOfferAndLongChain);

        var line = new DotsAndBoxesAi(new Random(1)).ChooseLine(board, DotsPlayer.Two, Difficulty.Hard);

        Assert.Equal(1, line); // the far end: no box now, but the opponent then has to open the 7-chain
    }

    [Fact]
    public void Medium_just_takes_the_boxes()
    {
        var board = AllBut(TwoOnOfferAndLongChain);

        var line = new DotsAndBoxesAi(new Random(1)).ChooseLine(board, DotsPlayer.Two, Difficulty.Medium);

        Assert.Equal(13, line);
    }

    [Fact]
    public void Hard_takes_everything_when_nothing_is_left_behind()
    {
        var board = AllBut(13, 1);

        var line = new DotsAndBoxesAi(new Random(1)).ChooseLine(board, DotsPlayer.Two, Difficulty.Hard);

        Assert.Equal(13, line);
    }

    [Fact]
    public void Easy_can_ignore_a_box_on_offer()
    {
        var board = new DotsAndBoxesBoard(3);
        board.Draw(0, DotsPlayer.One);
        board.Draw(3, DotsPlayer.One);
        board.Draw(12, DotsPlayer.One);

        // coin flip 1 = don't take, then the first empty line (1)
        var line = new DotsAndBoxesAi(new FixedRandom(1, 0)).ChooseLine(board, DotsPlayer.Two, Difficulty.Easy);

        Assert.Equal(1, line);
    }

    [Fact]
    public void Returns_minus_one_on_a_full_board()
    {
        var board = AllBut();

        Assert.Equal(-1, new DotsAndBoxesAi(new Random(1)).ChooseLine(board, DotsPlayer.Two, Difficulty.Hard));
    }

    [Theory]
    [InlineData(3, Difficulty.Medium)]
    [InlineData(4, Difficulty.Medium)]
    [InlineData(5, Difficulty.Medium)]
    [InlineData(5, Difficulty.Easy)]
    public void Hard_beats_weaker_levels_most_of_the_time(int size, Difficulty weaker)
    {
        var hardWins = 0;
        var weakerWins = 0;
        const int games = 20;

        for (var seed = 0; seed < games; seed++)
        {
            var hard = new DotsAndBoxesAi(new Random(seed));
            var other = new DotsAndBoxesAi(new Random(seed + 1000));
            var board = new DotsAndBoxesBoard(size);
            var hardSide = seed % 2 == 0 ? DotsPlayer.One : DotsPlayer.Two; // take turns starting
            var toMove = DotsPlayer.One;

            while (!board.IsFull)
            {
                var line = toMove == hardSide
                    ? hard.ChooseLine(board, toMove, Difficulty.Hard)
                    : other.ChooseLine(board, toMove, weaker);
                if (board.Draw(line, toMove) == 0) toMove = DotsAndBoxesRules.Other(toMove);
            }

            var hardScore = board.Score(hardSide);
            var otherScore = board.Score(DotsAndBoxesRules.Other(hardSide));
            if (hardScore > otherScore) hardWins++;
            if (otherScore > hardScore) weakerWins++;
        }

        Assert.True(hardWins >= games * 3 / 4, $"Hard won {hardWins}, {weaker} won {weakerWins} of {games}");
    }
}
