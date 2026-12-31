using bateka.games.Services.Matches;
using bateka.games.Services.Models;
using bateka.games.Services.Tests.Fakes;
using bateka.games.Shared.Contracts.Games;
using bateka.games.Shared.Contracts.Matches;
using static bateka.games.Services.Tests.Fakes.MatchTable;
using static bateka.games.Services.Tests.Fakes.TestUsers;
using P = bateka.games.Services.Tests.TestData.Players;

namespace bateka.games.Services.Tests.Matches;

public sealed class MatchRecordTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public void Wins_losses_and_draws_count_from_either_seat()
    {
        var record = Assert.Single(MatchRecordCalculator.For("me",
        [
            Finished("me", "ana", winner: "me", minute: 1),
            Finished("ana", "me", winner: "me", minute: 2),
            Finished("ana", "me", winner: "ana", minute: 4),
            Finished("me", "ana", winner: null, minute: 3)
        ]));

        Assert.Equal("ana", record.Opponent);
        Assert.Equal((2, 1, 1), (record.Wins, record.Losses, record.Draws));
        Assert.Equal(P.At(4), record.LastPlayedAt);
    }

    [Fact]
    public void Games_are_counted_apart_most_played_first()
    {
        var record = Assert.Single(MatchRecordCalculator.For("me",
        [
            Finished("me", "ana", winner: "ana", minute: 1, GameKind.TicTacToe),
            Finished("me", "ana", winner: "me", minute: 2, GameKind.Battleship),
            Finished("me", "ana", winner: "me", minute: 3, GameKind.Battleship)
        ]));

        Assert.Equal([new GameRecordDto(GameKind.Battleship, 2, 0, 0), new GameRecordDto(GameKind.TicTacToe, 0, 1, 0)], record.Games);
        Assert.Equal((2, 1, 0), (record.Wins, record.Losses, record.Draws));
    }

    [Fact]
    public void The_opponent_you_met_last_comes_first()
    {
        var records = MatchRecordCalculator.For("me",
        [
            Finished("me", "ana", winner: "me", minute: 1),
            Finished("eva", "me", winner: "eva", minute: 2)
        ]);

        Assert.Equal(["eva", "ana"], records.Select(record => record.Opponent));
    }

    [Fact]
    public async Task Both_players_see_the_same_match_from_their_own_side()
    {
        var table = new MatchTable();
        var match = await table.StartAsync();
        Ok(await table.As(Bo).ResignAsync(match.Id, Ct));

        var anas = Assert.Single(await table.RecordsOf(Ana).GetAsync(Ct));
        var bos = Assert.Single(await table.RecordsOf(Bo).GetAsync(Ct));

        Assert.Equal(("Bo", 1, 0), (anas.Opponent, anas.Wins, anas.Losses));
        Assert.Equal(("ana", 0, 1), (bos.Opponent, bos.Wins, bos.Losses));
    }

    [Fact]
    public async Task Open_and_cancelled_matches_dont_count()
    {
        var table = new MatchTable();
        await table.StartAsync();
        Ok(await table.As(Ana).ResignAsync(Ok(await table.InviteAsync()).Id, Ct));

        Assert.Empty(await table.RecordsOf(Ana).GetAsync(Ct));
        Assert.Empty(await table.RecordsOf(Eva).GetAsync(Ct));
    }

    private static FinishedMatch Finished(string creator, string opponent, string? winner, int minute, GameKind game = GameKind.ConnectFour) =>
        new(game, creator, opponent, winner, P.At(minute));
}
