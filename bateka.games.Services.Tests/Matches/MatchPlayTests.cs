using bateka.games.Services.Matches;
using bateka.games.Services.Results;
using bateka.games.Services.Tests.Fakes;
using bateka.games.Shared.Contracts.Games;
using bateka.games.Shared.Contracts.Matches;
using static bateka.games.Services.Tests.Fakes.MatchTable;
using static bateka.games.Services.Tests.Fakes.TestUsers;

namespace bateka.games.Services.Tests.Matches;

public sealed class MatchPlayTests
{
    private readonly MatchTable _table = new();

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task A_whole_game_ends_with_the_winner()
    {
        var match = await _table.StartAsync();
        var first = match.PlayerToMove;

        match = await _table.PlayToTheEndAsync(match);

        Assert.Equal(MatchStatus.Finished, match.Status);
        Assert.Equal(MatchEndReason.Won, match.EndReason);
        Assert.Equal(first, match.Winner);
        Assert.Null(match.PlayerToMove);
        Assert.Null(match.MoveDeadline);
        Refused(ServiceStatus.Conflict, MatchMessages.NotPlaying, await _table.MoveAsync(match, Ana, 8));
    }

    [Fact]
    public async Task A_full_board_without_a_line_is_a_draw()
    {
        var match = await _table.StartAsync();

        foreach (var square in new[] { 0, 1, 2, 4, 3, 5, 7, 6, 8 }) match = await _table.PlayAsync(match, square);

        Assert.Equal(MatchEndReason.Draw, match.EndReason);
        Assert.Null(match.Winner);
    }

    [Fact]
    public async Task Moves_out_of_turn_or_off_the_rules_are_refused_and_change_nothing()
    {
        var match = await _table.StartAsync();
        match = await _table.PlayAsync(match, 4);
        var toMove = Named(match.PlayerToMove);

        Refused(ServiceStatus.Invalid, MatchMessages.NotYourTurn, await _table.MoveAsync(match, NotToMove(match), 0));
        Refused(ServiceStatus.Invalid, MatchMessages.Taken, await _table.MoveAsync(match, toMove, 4));
        Refused(ServiceStatus.Invalid, MatchMessages.OffTheBoard, await _table.MoveAsync(match, toMove, 9));

        Assert.Equal([4], Assert.Single(_table.Store.All).Moves);
    }

    [Fact]
    public async Task A_stranger_can_neither_see_move_nor_resign()
    {
        var match = await _table.StartAsync();

        Refused(ServiceStatus.NotFound, MatchMessages.NotFound, await _table.As(Eva).GetAsync(match.Id, Ct));
        Refused(ServiceStatus.NotFound, MatchMessages.NotFound, await _table.MoveAsync(match, Eva, 0));
        Refused(ServiceStatus.NotFound, MatchMessages.NotFound, await _table.As(Eva).ResignAsync(match.Id, Ct));
        Assert.Empty(await _table.As(Eva).ListMineAsync(Ct));
    }

    [Fact]
    public async Task Each_move_starts_a_fresh_clock()
    {
        var match = await _table.StartAsync();
        _table.Clock.Advance(TimeSpan.FromSeconds(50));

        match = await _table.PlayAsync(match, 0);

        Assert.Equal(_table.Clock.UtcNow.AddSeconds(60), match.MoveDeadline);
    }

    [Fact]
    public async Task A_move_after_the_deadline_loses()
    {
        var match = await _table.StartAsync();
        var late = Named(match.PlayerToMove);
        _table.Clock.Advance(TimeSpan.FromSeconds(60));

        Refused(ServiceStatus.Conflict, MatchMessages.TimeUp, await _table.MoveAsync(match, late, 0));

        var ended = Ok(await _table.As(late).GetAsync(match.Id, Ct));
        Assert.Equal(MatchEndReason.TimedOut, ended.EndReason);
        Assert.Equal(NotToMove(match).Username, ended.Winner);
    }

    [Fact]
    public async Task Resigning_gives_the_other_the_win()
    {
        var match = await _table.StartAsync();

        var ended = Ok(await _table.As(Bo).ResignAsync(match.Id, Ct));

        Assert.Equal(MatchEndReason.Resigned, ended.EndReason);
        Assert.Equal("ana", ended.Winner);
        Refused(ServiceStatus.Conflict, MatchMessages.NotPlaying, await _table.As(Ana).ResignAsync(match.Id, Ct));
    }

    [Fact]
    public async Task A_move_saved_just_after_the_other_resigned_doesnt_undo_it()
    {
        var match = await _table.StartAsync();
        var other = NotToMove(match);
        _table.Store.BeforeNextSave = async () => Ok(await _table.As(other).ResignAsync(match.Id, Ct));

        Refused(ServiceStatus.Conflict, MatchMessages.ChangedMeanwhile, await _table.MoveAsync(match, Named(match.PlayerToMove), 0));

        Assert.Equal(MatchStatus.Finished, Assert.Single(_table.Store.All).Status);
    }

    [Fact]
    public async Task Every_change_is_pushed_to_both_players_with_names_not_ids()
    {
        var match = await _table.StartAsync();
        _table.Notifier.Pushes.Clear();

        match = await _table.PlayAsync(match, 0);

        Assert.Equal([Ana.Id.ToString(), Bo.Id.ToString()], _table.Notifier.Pushes.Select(push => push.UserId).Order());
        Assert.All(_table.Notifier.Pushes, push =>
        {
            Assert.Equal([0], push.Match.Moves);
            Assert.Equal(match.PlayerToMove, push.Match.PlayerToMove);
            Assert.Equal("ana", push.Match.Creator);
            Assert.Equal("Bo", push.Match.Opponent);
        });
    }

    [Fact]
    public async Task A_refused_move_is_not_pushed()
    {
        var match = await _table.StartAsync();
        _table.Notifier.Pushes.Clear();

        await _table.MoveAsync(match, NotToMove(match), 0);

        Assert.Empty(_table.Notifier.Pushes);
    }

    [Fact]
    public async Task Listing_your_matches_ends_the_ones_whose_time_is_up()
    {
        await _table.StartAsync();
        _table.Clock.Advance(TimeSpan.FromMinutes(5));

        var mine = await _table.As(Ana).ListMineAsync(Ct);

        Assert.Equal(MatchEndReason.TimedOut, Assert.Single(mine).EndReason);
        Assert.Equal(MatchStatus.Finished, Assert.Single(_table.Store.All).Status);
    }
}
