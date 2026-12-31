using Bateka.Users.Auth;
using bateka.games.Engine.Battleship;
using bateka.games.Services.Matches;
using bateka.games.Services.Results;
using bateka.games.Services.Tests.Fakes;
using bateka.games.Shared.Contracts.Games;
using bateka.games.Shared.Contracts.Matches;
using static bateka.games.Services.Tests.Fakes.MatchTable;
using static bateka.games.Services.Tests.Fakes.TestUsers;

namespace bateka.games.Services.Tests.Matches;

public sealed class BattleshipMatchTests
{
    private readonly MatchTable _table = new();
    private readonly Dictionary<string, BattleshipFleet> _fleets = new()
    {
        [Ana.Username] = BattleshipFleet.CreateRandom(new Random(1)),
        [Bo.Username] = BattleshipFleet.CreateRandom(new Random(2))
    };

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Playing_starts_when_both_fleets_are_placed()
    {
        var match = await _table.StartAsync(GameKind.Battleship);
        Assert.Equal(MatchStatus.Placing, match.Status);
        Assert.Null(match.PlayerToMove);
        Assert.Equal(_table.Clock.UtcNow.AddMinutes(2), match.MoveDeadline); // a minute per move, but two to place

        match = Ok(await PlaceAsync(match, Bo));
        Assert.Equal(MatchStatus.Placing, match.Status);
        Assert.True(Ok(await _table.As(Ana).GetAsync(match.Id, Ct)).Battleship!.OpponentPlaced);

        match = Ok(await PlaceAsync(match, Ana));
        Assert.Equal(MatchStatus.Playing, match.Status);
        Assert.NotNull(match.PlayerToMove);
        Assert.Equal(_table.Clock.UtcNow.AddMinutes(1), match.MoveDeadline);
    }

    [Fact]
    public async Task Both_placing_at_the_same_moment_keeps_both_fleets()
    {
        var match = await _table.StartAsync(GameKind.Battleship);
        _table.Store.BeforeNextSave = async () => Ok(await PlaceAsync(match, Ana));

        Assert.Equal(MatchStatus.Playing, Ok(await PlaceAsync(match, Bo)).Status);

        var stored = Assert.Single(_table.Store.All);
        Assert.Equal(_fleets["ana"].ToCodes(), stored.CreatorFleet);
        Assert.Equal(_fleets["Bo"].ToCodes(), stored.OpponentFleet);
    }

    [Fact]
    public async Task A_fleet_is_placed_once_and_only_by_a_player()
    {
        var match = await _table.StartAsync(GameKind.Battleship);
        Ok(await PlaceAsync(match, Bo));

        Refused(ServiceStatus.Conflict, MatchMessages.AlreadyPlaced, await PlaceAsync(match, Bo));
        Refused(ServiceStatus.NotFound, MatchMessages.NotFound, await PlaceAsync(match, Eva));
        Refused(ServiceStatus.Conflict, MatchMessages.NotPlaying, await _table.MoveAsync(match, Bo, 0));
    }

    [Fact]
    public async Task Other_games_take_no_fleet()
    {
        var match = await _table.StartAsync();

        Refused(ServiceStatus.Conflict, MatchMessages.NotPlacing, await PlaceAsync(match, Bo));
    }

    [Fact]
    public async Task Leaving_while_placing_calls_it_off_without_a_loser()
    {
        var match = await _table.StartAsync(GameKind.Battleship);
        Ok(await PlaceAsync(match, Ana));

        var ended = Ok(await _table.As(Bo).ResignAsync(match.Id, Ct));

        Assert.Equal(MatchStatus.Cancelled, ended.Status);
        Assert.Null(ended.Winner);
    }

    [Fact]
    public async Task A_whole_game_never_gives_away_an_unsunk_ship()
    {
        var match = await _table.StartAsync(GameKind.Battleship);
        await PlaceAsync(match, Bo);
        match = Ok(await PlaceAsync(match, Ana));

        // both shoot the board from the first cell to the last
        var nextShot = new Dictionary<string, int> { [Ana.Username] = 0, [Bo.Username] = 0 };
        while (match.Status == MatchStatus.Playing)
        {
            match = await _table.PlayAsync(match, nextShot[match.PlayerToMove!]++);
        }

        Assert.Equal(MatchEndReason.Won, match.EndReason);
        Assert.NotEmpty(_table.Notifier.Pushes);
        Assert.All(_table.Notifier.Pushes.Where(push => push.Match.Battleship is not null), AssertNothingLeaked);
    }

    /// <summary>Your own ships are yours, and of theirs you only get the sunk ones — or all, once it's over.</summary>
    private void AssertNothingLeaked((string UserId, MatchDto Match) push)
    {
        var view = push.Match.Battleship!;
        var (mine, theirs) = push.UserId == Ana.Id.ToString() ? (_fleets["ana"], _fleets["Bo"]) : (_fleets["Bo"], _fleets["ana"]);

        if (view.YourShips is not null) Assert.Equal(mine.Ships, view.YourShips);
        if (push.Match.Status == MatchStatus.Finished)
        {
            Assert.Equal(theirs.Ships, view.OpponentShips);
            return;
        }

        Assert.All(view.OpponentShips, ship => Assert.All(ship.Cells()!, cell => Assert.Equal(SeaCell.Sunk, view.OpponentSea![cell])));
    }

    private Task<ServiceResult<MatchDto>> PlaceAsync(MatchDto match, AuthUser player) =>
        _table.As(player).PlaceFleetAsync(
            match.Id, new PlaceFleetRequest { Ships = _fleets.GetValueOrDefault(player.Username, _fleets["ana"]).Ships }, Ct);
}
