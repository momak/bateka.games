using bateka.games.Engine.DotsAndBoxes;

namespace bateka.games.Engine.Tests.DotsAndBoxes;

public sealed class DotsAndBoxesChainsTests
{
    private static DotsAndBoxesChain Chain(int length) => new(Enumerable.Range(0, length).ToList(), IsLoop: false);

    private static DotsAndBoxesChain Loop(int length) => new(Enumerable.Range(0, length).ToList(), IsLoop: true);

    [Fact]
    public void Nothing_left_is_worth_nothing() => Assert.Equal(0, new DotsAndBoxesChains().Value([]));

    [Theory]
    [InlineData(1, -1)]
    [InlineData(3, -3)]
    [InlineData(7, -7)]
    public void Opening_the_last_chain_gives_it_all_away(int length, int value) =>
        Assert.Equal(value, new DotsAndBoxesChains().Value([Chain(length)]));

    [Fact]
    public void Two_threes_cost_the_opener_two()
    {
        // they take 1 and hand back 2; you take 2 and must open the other 3: you 2, they 4
        Assert.Equal(-2, new DotsAndBoxesChains().Value([Chain(3), Chain(3)]));
    }

    [Fact]
    public void Two_singles_split_evenly() =>
        Assert.Equal(0, new DotsAndBoxesChains().Value([Chain(1), Chain(1)]));

    [Fact]
    public void A_lone_loop_gives_all_four_away() =>
        Assert.Equal(-4, new DotsAndBoxesChains().Value([Loop(4)]));

    [Fact]
    public void Finds_the_two_chain_and_the_seven_chain()
    {
        var board = new DotsAndBoxesBoard(3);
        int[] empty = [13, 1, 2, 5, 18, 17, 6, 21, 22, 11];
        foreach (var line in Enumerable.Range(0, board.LineCount).Except(empty)) board.Draw(line, DotsPlayer.One);

        var chains = DotsAndBoxesChains.Find(board);

        Assert.Equal([2, 7], chains.Select(chain => chain.Length).Order());
        Assert.All(chains, chain => Assert.False(chain.IsLoop));
    }

    [Fact]
    public void Finds_a_loop()
    {
        // boxes 0, 1, 3, 4 joined in a ring, everything else drawn
        var board = new DotsAndBoxesBoard(3);
        int[] empty = [13, 17, 3, 4];
        foreach (var line in Enumerable.Range(0, board.LineCount).Except(empty)) board.Draw(line, DotsPlayer.One);

        var chain = Assert.Single(DotsAndBoxesChains.Find(board));

        Assert.True(chain.IsLoop);
        Assert.Equal(4, chain.Length);
    }
}
