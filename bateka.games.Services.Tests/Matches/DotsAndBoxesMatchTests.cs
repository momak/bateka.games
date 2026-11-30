using bateka.games.Services.Matches;
using bateka.games.Shared.Contracts.Games;
using bateka.games.Shared.Contracts.Matches;
using bateka.games.Shared.Matches;
using bateka.games.Shared.Validation;
using M = bateka.games.Services.Tests.TestData.Matches;

namespace bateka.games.Services.Tests.Matches;

public sealed class DotsAndBoxesMatchTests
{
    // 3×3: lines 0 (top), 3 (bottom), 12 (left) and 13 (right) close box 0
    private static readonly int[] FirstClosesBoxZero = [0, 3, 12, 5, 13];

    [Fact]
    public void The_turn_passes_after_a_line_that_closes_nothing()
    {
        Assert.Equal(MatchSide.Second, MatchRules.SideToMove(GameKind.DotsAndBoxes, [0], boardSize: 3));
        Assert.Equal(MatchSide.First, MatchRules.SideToMove(GameKind.DotsAndBoxes, [0, 3], boardSize: 3));
    }

    [Fact]
    public void Closing_a_box_keeps_the_turn()
    {
        // First: 0, 12, 13 — Second: 3, 5. The fifth move (13, by First) closes box 0.
        var position = MatchRules.Replay(GameKind.DotsAndBoxes, FirstClosesBoxZero, boardSize: 3);

        Assert.Equal(MatchSide.First, position.Cells[0]);
        Assert.Equal(MatchSide.First, position.ToMove);
        Assert.False(position.IsOver);
    }

    [Theory]
    [InlineData(13, MatchMoveCheck.Taken)]
    [InlineData(24, MatchMoveCheck.OffTheBoard)]
    [InlineData(23, MatchMoveCheck.Ok)]
    public void Lines_are_checked(int line, MatchMoveCheck expected)
    {
        Assert.Equal(expected, MatchRules.Check(GameKind.DotsAndBoxes, FirstClosesBoxZero, line, boardSize: 3));
    }

    [Fact]
    public void A_full_board_ends_with_the_most_boxes_winning()
    {
        // every line in order: First draws 0, then each closing move keeps the turn
        var moves = Enumerable.Range(0, 24).ToList();
        var position = MatchRules.Replay(GameKind.DotsAndBoxes, moves, boardSize: 3);

        Assert.True(position.IsOver);
        var first = position.Cells.Count(owner => owner == MatchSide.First);
        var second = position.Cells.Count(owner => owner == MatchSide.Second);
        Assert.Equal(9, first + second);
        Assert.Equal(first > second ? MatchSide.First : MatchSide.Second, position.Winner);
        Assert.Equal(MatchMoveCheck.GameOver, MatchRules.Check(GameKind.DotsAndBoxes, moves, 0, boardSize: 3));
    }

    [Fact]
    public void A_board_size_is_needed()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => MatchRules.Replay(GameKind.DotsAndBoxes, [0]));
        Assert.Throws<ArgumentOutOfRangeException>(() => MatchRules.Replay(GameKind.DotsAndBoxes, [0], boardSize: 7));
    }

    [Fact]
    public void The_player_who_closed_a_box_is_still_to_move()
    {
        var match = M.Playing(FirstClosesBoxZero);
        match.Game = GameKind.DotsAndBoxes;
        match.BoardSize = 3;

        Assert.Equal(M.Ana, MatchPlayers.ToMove(match)); // Ana sits first and just closed box 0
    }

    [Theory]
    [InlineData(GameKind.DotsAndBoxes, 4, true)]
    [InlineData(GameKind.DotsAndBoxes, null, false)]
    [InlineData(GameKind.DotsAndBoxes, 6, false)]
    [InlineData(GameKind.ConnectFour, null, true)]
    [InlineData(GameKind.ConnectFour, 4, false)]
    public void Only_dots_and_boxes_invites_carry_a_board_size(GameKind game, int? size, bool valid)
    {
        var request = new CreateMatchRequest { Game = game, BoardSize = size, MoveSeconds = MatchLimits.OneMinute };

        Assert.Equal(valid, new CreateMatchRequestValidator().Validate(request).IsValid);
    }
}
