using bateka.games.Services.Matches;
using bateka.games.Services.Results;
using bateka.games.Services.Tests.Fakes;
using bateka.games.Shared.Contracts.Games;
using bateka.games.Shared.Contracts.Matches;
using static bateka.games.Services.Tests.Fakes.MatchTable;
using static bateka.games.Services.Tests.Fakes.TestUsers;

namespace bateka.games.Services.Tests.Matches;

public sealed class MatchClockServiceTests
{
    private readonly MatchTable _table = new();

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task It_ends_only_what_is_due_and_tells_both_players()
    {
        var due = await _table.StartAsync();
        _table.Clock.Advance(TimeSpan.FromSeconds(30));
        var stillRunning = await _table.StartAsync();
        _table.Notifier.Pushes.Clear();
        _table.Clock.Advance(TimeSpan.FromSeconds(30));

        Assert.Equal(1, await _table.ClockService().TickAsync(Ct));

        Assert.Equal(2, _table.Notifier.Pushes.Count);
        Assert.All(_table.Notifier.Pushes, push => Assert.Equal((due.Id, MatchEndReason.TimedOut), (push.Match.Id, push.Match.EndReason)));
        Assert.Equal(MatchStatus.Playing, Ok(await _table.As(Ana).GetAsync(stillRunning.Id, Ct)).Status);
        Assert.Equal(0, await _table.ClockService().TickAsync(Ct));
    }

    [Fact]
    public async Task When_a_player_ends_it_at_the_same_moment_their_ending_stands()
    {
        var match = await _table.StartAsync();
        _table.Clock.Advance(TimeSpan.FromSeconds(60));
        _table.Store.BeforeNextSave = async () => await _table.As(Ana).GetAsync(match.Id, Ct); // applies the clock too

        Assert.Equal(0, await _table.ClockService().TickAsync(Ct));

        Assert.Equal(MatchStatus.Finished, Assert.Single(_table.Store.All).Status);
        Assert.Equal(2, _table.Notifier.Pushes.Count(push => push.Match.Status == MatchStatus.Finished)); // once each
    }

    [Fact]
    public async Task It_closes_old_invites_and_unplaced_battleship_matches()
    {
        Ok(await _table.InviteAsync());
        await _table.StartAsync(GameKind.Battleship);
        _table.Clock.Advance(TimeSpan.FromDays(1));

        Assert.Equal(2, await _table.ClockService().TickAsync(Ct));

        Assert.Equal([MatchEndReason.InviteExpired, MatchEndReason.FleetsNotPlaced],
            _table.Store.All.Select(match => match.EndReason!.Value).Order());
    }
}
