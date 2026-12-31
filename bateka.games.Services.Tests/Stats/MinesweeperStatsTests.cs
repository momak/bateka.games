using bateka.games.Engine;
using bateka.games.Services.Achievements;
using bateka.games.Services.Boards;
using bateka.games.Services.Stats;
using bateka.games.Shared.Contracts.Games;
using P = bateka.games.Services.Tests.TestData.Players;

namespace bateka.games.Services.Tests.Stats;

public sealed class MinesweeperStatsTests
{
    private static readonly BoardKey HardBoard = new(GameKind.Minesweeper, Difficulty.Hard, null);

    [Fact]
    public void Stats_keep_the_fastest_win_per_difficulty()
    {
        var stats = GameStatsCalculator.For(
        [
            P.Minesweeper("ana", GameOutcome.Win, 90_500, minute: 1),
            P.Minesweeper("ana", GameOutcome.Win, 80_250, minute: 2),
            P.Minesweeper("ana", GameOutcome.Loss, 3_000, minute: 3), // quicker, but lost
            P.Minesweeper("ana", GameOutcome.Win, 20_000, minute: 4, Difficulty.Easy)
        ]).Minesweeper;

        Assert.Equal(4, stats.GamesPlayed);
        Assert.Equal(3, stats.Wins);
        Assert.Equal(1, stats.Losses);
        Assert.Equal(2, stats.LongestWinStreak);
        Assert.Equal(80_250, stats.BestMs(Difficulty.Hard));
        Assert.Equal(20_000, stats.BestMs(Difficulty.Easy));
        Assert.Null(stats.BestMs(Difficulty.Medium));
    }

    [Fact]
    public void The_board_ranks_the_fastest_win_and_leaves_out_who_never_won()
    {
        var standings = LeaderboardCalculator.Standings(HardBoard,
        [
            P.Minesweeper("ana", GameOutcome.Win, 90_000, minute: 1),
            P.Minesweeper("marko", GameOutcome.Win, 89_999, minute: 2),
            P.Minesweeper("eva", GameOutcome.Loss, 1_000, minute: 3),
            P.Minesweeper("marko", GameOutcome.Loss, 2_000, minute: 4),
            P.Minesweeper("ana", GameOutcome.Win, 10_000, minute: 5, Difficulty.Easy) // another board
        ]);

        Assert.Equal(["marko", "ana"], standings.Select(entry => entry.Player));
        Assert.Equal(89_999, standings[0].Value);
        Assert.Equal(2, standings[0].Games);
    }

    [Fact]
    public void A_faster_win_passes_and_a_loss_never_does()
    {
        var before = new[] { P.Minesweeper("ana", GameOutcome.Win, 60_000, minute: 1) };

        Assert.Equal(["ana"], PassCalculator.Passed(before, P.Minesweeper("me", GameOutcome.Win, 59_000, minute: 2)));
        Assert.Empty(PassCalculator.Passed(before, P.Minesweeper("me", GameOutcome.Win, 61_000, minute: 2)));
        Assert.Empty(PassCalculator.Passed(before, P.Minesweeper("me", GameOutcome.Loss, 1_000, minute: 2)));
    }

    [Fact]
    public void A_personal_best_is_the_fastest_win_on_that_difficulty()
    {
        var before = GameStatsCalculator.For([P.Minesweeper("ana", GameOutcome.Win, 60_000, minute: 1)]);

        Assert.True(PersonalBestRule.IsPersonalBest(P.Minesweeper("ana", GameOutcome.Win, 59_999, minute: 2), before));
        Assert.False(PersonalBestRule.IsPersonalBest(P.Minesweeper("ana", GameOutcome.Win, 60_000, minute: 2), before));
        Assert.False(PersonalBestRule.IsPersonalBest(P.Minesweeper("ana", GameOutcome.Loss, 5_000, minute: 2), before));
        Assert.True(PersonalBestRule.IsPersonalBest(P.Minesweeper("ana", GameOutcome.Win, 99_000, minute: 2, Difficulty.Easy), before));
    }

    [Theory]
    [InlineData("ms.first-win", GameOutcome.Win, 90_000, Difficulty.Easy, true)]
    [InlineData("ms.first-win", GameOutcome.Loss, 90_000, Difficulty.Easy, false)]
    [InlineData("ms.quick-sweep", GameOutcome.Win, 30_000, Difficulty.Easy, true)]
    [InlineData("ms.quick-sweep", GameOutcome.Win, 30_001, Difficulty.Easy, false)]
    [InlineData("ms.quick-sweep", GameOutcome.Loss, 5_000, Difficulty.Easy, false)]
    [InlineData("ms.bomb-squad", GameOutcome.Win, 200_000, Difficulty.Hard, true)]
    [InlineData("ms.bomb-squad", GameOutcome.Win, 200_000, Difficulty.Medium, false)]
    [InlineData("ms.bomb-squad", GameOutcome.Loss, 200_000, Difficulty.Hard, false)]
    public void Achievements(string key, GameOutcome outcome, int milliseconds, Difficulty difficulty, bool unlocked)
    {
        var results = new[] { P.Minesweeper("ana", outcome, milliseconds, minute: 1, difficulty) };
        var context = new AchievementContext(results, GameStatsCalculator.For(results));

        Assert.Equal(unlocked, AchievementCatalog.All.Single(a => a.Key == key).IsUnlocked(context));
    }
}
