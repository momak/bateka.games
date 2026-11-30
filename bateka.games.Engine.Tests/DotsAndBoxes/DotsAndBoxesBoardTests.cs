using bateka.games.Engine.DotsAndBoxes;

namespace bateka.games.Engine.Tests.DotsAndBoxes;

public sealed class DotsAndBoxesBoardTests
{
    [Theory]
    [InlineData(3, 24, 9)]
    [InlineData(4, 40, 16)]
    [InlineData(5, 60, 25)]
    public void Sizes_have_the_expected_lines_and_boxes(int size, int lines, int boxes)
    {
        var board = new DotsAndBoxesBoard(size);

        Assert.Equal(lines, board.LineCount);
        Assert.Equal(boxes, board.BoxCount);
    }

    [Theory]
    [InlineData(2)]
    [InlineData(6)]
    public void Other_sizes_are_refused(int size) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new DotsAndBoxesBoard(size));

    [Fact]
    public void Lines_are_numbered_horizontals_first_then_verticals()
    {
        var board = new DotsAndBoxesBoard(3);

        Assert.Equal([0, 3, 12, 13], board.Sides(0));
        Assert.Equal([8, 11, 22, 23], board.Sides(8));
        Assert.Equal((0, -1), board.Boxes(0));   // top edge
        Assert.Equal((0, 3), board.Boxes(3));    // between box 0 and the one below
        Assert.Equal((0, -1), board.Boxes(12));  // left edge
        Assert.Equal((0, 1), board.Boxes(13));   // between box 0 and box 1
        Assert.Equal((8, -1), board.Boxes(23));  // right edge
        Assert.Equal((false, 2, 3), board.Locate(23));
    }

    [Fact]
    public void The_fourth_side_closes_the_box_for_whoever_drew_it()
    {
        var board = new DotsAndBoxesBoard(3);

        Assert.Equal(0, board.Draw(0, DotsPlayer.One));
        Assert.Equal(0, board.Draw(3, DotsPlayer.Two));
        Assert.Equal(0, board.Draw(12, DotsPlayer.One));
        Assert.Equal(1, board.WouldClose(13));
        Assert.False(board.IsSafe(13));
        Assert.Equal(1, board.Draw(13, DotsPlayer.Two));

        Assert.Equal(DotsPlayer.Two, board.Owner(0));
        Assert.Equal(1, board.Score(DotsPlayer.Two));
        Assert.Equal(-1, board.Draw(13, DotsPlayer.One));
    }

    [Fact]
    public void A_line_between_two_three_sided_boxes_closes_both()
    {
        var board = new DotsAndBoxesBoard(3);
        foreach (var line in new[] { 0, 3, 12, 1, 4, 14 }) board.Draw(line, DotsPlayer.One);

        Assert.Equal(2, board.Draw(13, DotsPlayer.Two));
        Assert.Equal(2, board.Score(DotsPlayer.Two));
    }

    [Fact]
    public void Replay_keeps_the_turn_after_a_box_is_closed()
    {
        var replay = DotsAndBoxesBoard.Replay(3, [0, 3, 12, 13]);

        Assert.NotNull(replay);
        Assert.Equal(DotsPlayer.Two, replay.Board.Owner(0));
        Assert.Equal(DotsPlayer.Two, replay.ToMove);       // Two closed it, so Two goes again

        var next = DotsAndBoxesBoard.Replay(3, [0, 3, 12, 13, 5]);
        Assert.Equal(DotsPlayer.One, next!.ToMove);
    }

    [Fact]
    public void Replay_refuses_a_line_drawn_twice_or_off_the_board()
    {
        Assert.Null(DotsAndBoxesBoard.Replay(3, [0, 0]));
        Assert.Null(DotsAndBoxesBoard.Replay(3, [24]));
        Assert.Null(DotsAndBoxesBoard.Replay(7, [0]));
    }
}
