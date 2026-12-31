using bateka.games.Services.Matches;
using bateka.games.Services.Results;
using bateka.games.Services.Tests.Fakes;
using bateka.games.Shared.Contracts.Games;
using bateka.games.Shared.Contracts.Matches;
using static bateka.games.Services.Tests.Fakes.MatchTable;
using static bateka.games.Services.Tests.Fakes.TestUsers;

namespace bateka.games.Services.Tests.Matches;

public sealed class MatchRematchTests
{
    private readonly MatchTable _table = new();

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task A_rematch_is_the_same_game_as_an_invite_for_the_other()
    {
        var match = await _table.StartAsync(GameKind.DotsAndBoxes, boardSize: 4);
        Ok(await _table.As(Ana).ResignAsync(match.Id, Ct));

        var rematch = Ok(await _table.As(Bo).RematchAsync(match.Id, Ct));

        Assert.NotEqual(match.Id, rematch.Id);
        Assert.Equal(MatchStatus.Waiting, rematch.Status);
        Assert.Equal(GameKind.DotsAndBoxes, rematch.Game);
        Assert.Equal(4, rematch.BoardSize);
        Assert.Equal(match.MoveSeconds, rematch.MoveSeconds);
        Assert.Equal("Bo", rematch.Creator);
        Assert.Equal("ana", rematch.Invited);
        Assert.Equal(rematch.Id, Ok(await _table.As(Ana).GetAsync(match.Id, Ct)).RematchId);
    }

    [Fact]
    public async Task Whoever_asks_second_gets_the_first_ones_rematch()
    {
        var match = await _table.PlayToTheEndAsync(await _table.StartAsync());

        var first = Ok(await _table.As(Ana).RematchAsync(match.Id, Ct));
        var second = Ok(await _table.As(Bo).RematchAsync(match.Id, Ct));

        Assert.Equal(first.Id, second.Id);
        Assert.Equal(2, _table.Store.All.Count());
    }

    [Fact]
    public async Task Asking_at_the_same_moment_still_makes_one_rematch()
    {
        var match = await _table.PlayToTheEndAsync(await _table.StartAsync());
        MatchDto? anas = null;
        _table.Store.BeforeNextSave = async () => anas = Ok(await _table.As(Ana).RematchAsync(match.Id, Ct));

        var bos = Ok(await _table.As(Bo).RematchAsync(match.Id, Ct));

        Assert.Equal(anas!.Id, bos.Id);
        Assert.Equal(2, _table.Store.All.Count());
    }

    [Fact]
    public async Task Only_a_players_finished_game_has_a_rematch()
    {
        var match = await _table.StartAsync();

        Refused(ServiceStatus.Conflict, MatchMessages.NoRematch, await _table.As(Ana).RematchAsync(match.Id, Ct));
        await _table.PlayToTheEndAsync(match);
        Refused(ServiceStatus.NotFound, MatchMessages.NotFound, await _table.As(Eva).RematchAsync(match.Id, Ct));
    }
}
