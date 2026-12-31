using bateka.games.Services.Matches;
using bateka.games.Services.Results;
using bateka.games.Services.Tests.Fakes;
using bateka.games.Shared.Contracts.Games;
using bateka.games.Shared.Contracts.Matches;
using static bateka.games.Services.Tests.Fakes.MatchTable;
using static bateka.games.Services.Tests.Fakes.TestUsers;

namespace bateka.games.Services.Tests.Matches;

public sealed class MatchInviteTests
{
    private readonly MatchTable _table = new();

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Anyone_with_the_link_can_see_and_take_an_open_invite()
    {
        var invite = Ok(await _table.InviteAsync());

        Assert.Equal(MatchStatus.Waiting, Ok(await _table.As(Eva).GetAsync(invite.Id, Ct)).Status);
        var match = Ok(await _table.As(Eva).JoinAsync(invite.Id, Ct));

        Assert.Equal(MatchStatus.Playing, match.Status);
        Assert.Equal("ana", match.Creator);
        Assert.Equal("eva", match.Opponent);
        Assert.Contains(match.PlayerToMove, new[] { "ana", "eva" });
    }

    [Fact]
    public async Task A_direct_invite_is_only_for_that_player()
    {
        var invite = Ok(await _table.InviteAsync(opponent: "bo")); // any case

        Assert.Equal("Bo", invite.Invited);
        Refused(ServiceStatus.NotFound, MatchMessages.NotFound, await _table.As(Eva).GetAsync(invite.Id, Ct));
        Refused(ServiceStatus.NotFound, MatchMessages.NotForYou, await _table.As(Eva).JoinAsync(invite.Id, Ct));
        Ok(await _table.As(Bo).JoinAsync(invite.Id, Ct));
    }

    [Theory]
    [InlineData("ana", MatchMessages.InviteYourself)]
    [InlineData("nobody", MatchMessages.UnknownPlayer)]
    [InlineData("eva", MatchMessages.UnknownPlayer)] // has an account, never played here
    public async Task Some_players_cannot_be_invited(string opponent, string message)
    {
        Refused(ServiceStatus.Invalid, message, await _table.InviteAsync(opponent: opponent));
        Assert.Empty(_table.Store.All);
    }

    [Fact]
    public async Task You_cannot_join_your_own_invite()
    {
        var invite = Ok(await _table.InviteAsync());

        Refused(ServiceStatus.Invalid, MatchMessages.OwnInvite, await _table.As(Ana).JoinAsync(invite.Id, Ct));
    }

    [Fact]
    public async Task The_second_one_to_open_the_link_is_too_late()
    {
        var match = await _table.StartAsync();

        Refused(ServiceStatus.Conflict, MatchMessages.AlreadyTaken, await _table.As(Eva).JoinAsync(match.Id, Ct));
        Refused(ServiceStatus.NotFound, MatchMessages.NotFound, await _table.As(Eva).GetAsync(match.Id, Ct));
    }

    [Fact]
    public async Task When_two_join_at_the_same_moment_one_gets_the_seat()
    {
        var invite = Ok(await _table.InviteAsync());
        _table.Store.BeforeNextSave = async () => Ok(await _table.As(Eva).JoinAsync(invite.Id, Ct));

        Refused(ServiceStatus.Conflict, MatchMessages.AlreadyTaken, await _table.As(Bo).JoinAsync(invite.Id, Ct));

        Assert.Equal(Eva.Id.ToString(), Assert.Single(_table.Store.All).OpponentId);
    }

    [Fact]
    public async Task A_withdrawn_invite_cannot_be_joined()
    {
        var invite = Ok(await _table.InviteAsync());
        var withdrawn = Ok(await _table.As(Ana).ResignAsync(invite.Id, Ct));

        Assert.Equal(MatchStatus.Cancelled, withdrawn.Status);
        Assert.Equal(MatchEndReason.Withdrawn, withdrawn.EndReason);
        Refused(ServiceStatus.Conflict, MatchMessages.NoLongerOpen, await _table.As(Bo).JoinAsync(invite.Id, Ct));
    }

    [Fact]
    public async Task An_invite_nobody_took_for_a_day_is_closed()
    {
        var invite = Ok(await _table.InviteAsync());
        _table.Clock.Advance(TimeSpan.FromDays(1));

        Refused(ServiceStatus.Conflict, MatchMessages.NoLongerOpen, await _table.As(Bo).JoinAsync(invite.Id, Ct));
        Assert.Equal(MatchEndReason.InviteExpired, Assert.Single(_table.Store.All).EndReason);
    }

    [Fact]
    public async Task A_direct_invite_is_pushed_to_both()
    {
        Ok(await _table.InviteAsync(opponent: "Bo"));

        Assert.Equal([Ana.Id.ToString(), Bo.Id.ToString()], _table.Notifier.Pushes.Select(push => push.UserId).Order());
    }
}
