using bateka.games.Engine;
using bateka.games.Repositories.Tests.Database;
using bateka.games.Services.Boards;
using bateka.games.Services.Models;
using bateka.games.Shared.Contracts.Games;
using static bateka.games.Repositories.Tests.Database.Rows;

namespace bateka.games.Repositories.Tests;

public sealed class GameResultRepositoryTests(PostgresServer server) : DatabaseTest(server)
{
    [Fact]
    public async Task Each_board_gets_only_its_own_results()
    {
        var snake = Result(Ana, GameKind.Snake, minute: 1);
        var sixPairs = Result(Ana, GameKind.Memory, minute: 2, pairs: 6);
        var eightPairs = Result(Ana, GameKind.Memory, minute: 3, pairs: 8);
        var hardMines = Result(Ana, GameKind.Minesweeper, minute: 4, Difficulty.Hard);
        var easyMines = Result(Ana, GameKind.Minesweeper, minute: 5, Difficulty.Easy);
        var rows = new[] { snake, sixPairs, eightPairs, hardMines, easyMines };
        await SaveAsync([.. rows]);

        await using var db = NewContext();
        var results = new GameResultRepository(db);
        foreach (var row in rows)
        {
            var onBoard = await results.ListForBoardAsync(BoardKey.For(row), Ct);
            Assert.Equal(row.Id, Assert.Single(onBoard).Id);
        }
    }

    [Fact]
    public async Task Results_come_oldest_first_and_only_the_users_own()
    {
        await SaveAsync(
            Result(Me, GameKind.Snake, minute: 2),
            Result(Ana, GameKind.Snake, minute: 3),
            Result(Me, GameKind.Memory, minute: 1, pairs: 6));

        await using var db = NewContext();
        var results = new GameResultRepository(db);

        Assert.Equal([At(1), At(2)], (await results.ListForUserAsync(Me, Ct)).Select(r => r.PlayedAt));
        Assert.Equal([At(2), At(3)], (await results.ListForGamesAsync([GameKind.Snake, GameKind.Mastermind], Ct)).Select(r => r.PlayedAt));
        Assert.Equal([At(1), At(2), At(3)], (await results.ListAllAsync(Ct)).Select(r => r.PlayedAt));
    }

    [Fact]
    public async Task Every_field_of_a_result_is_kept()
    {
        var saved = Result(Me, GameKind.Mastermind, minute: 1, Difficulty.Medium, pairs: 3);
        (saved.Score, saved.Length, saved.Moves, saved.DurationMs) = (810, 5, 4, 61_234);
        (saved.Columns, saved.Colours, saved.AllowRepeats, saved.GuessLimit) = (6, 8, true, 10);
        await SaveAsync(saved);

        await using var db = NewContext();

        Assert.Equivalent(saved, Assert.Single(await new GameResultRepository(db).ListAllAsync(Ct)), strict: true);
    }

    [Fact]
    public async Task The_counts_for_Healthchecks()
    {
        await SaveAsync(
            Result(Ana, GameKind.Snake, minute: 0),
            Result(Me, GameKind.Snake, minute: 10),
            Result(Me, GameKind.Snake, minute: 20),
            Result(Eva, GameKind.Snake, minute: 30));

        await using var db = NewContext();
        var counts = await new GamesStatsRepository(db).GetCountsAsync(dayAgo: At(20), activeSince: At(10), Ct);

        Assert.Equal(new GamesCounts(Games24h: 2, ActivePlayers: 2, TotalGames: 4), counts);
    }
}
