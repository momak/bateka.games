using bateka.games.Engine;
using bateka.games.Services.Achievements;
using bateka.games.Services.Boards;
using bateka.games.Services.Stats;
using bateka.games.Shared.Contracts.Games;
using P = bateka.games.Services.Tests.TestData.Players;

namespace bateka.games.Services.Tests.Stats;

public sealed class DotsAndBoxesStatsTests
{
    [Fact]
    public void Stats_count_wins_losses_draws_streaks_and_boxes()
    {
        var stats = GameStatsCalculator.For(
        [
            P.DotsAndBoxes("ana", boxes: 10, minute: 1),           // win
            P.DotsAndBoxes("ana", boxes: 11, minute: 2),           // win
            P.DotsAndBoxes("ana", boxes: 8, minute: 3),            // draw
            P.DotsAndBoxes("ana", boxes: 3, minute: 4, size: 3),   // loss
            P.DotsAndBoxes("ana", boxes: 20, minute: 5, size: 5)   // win
        ]).DotsAndBoxes;

        Assert.Equal(5, stats.GamesPlayed);
        Assert.Equal(3, stats.Wins);
        Assert.Equal(1, stats.Losses);
        Assert.Equal(1, stats.Draws);
        Assert.Equal(1, stats.CurrentStreak);
        Assert.Equal(2, stats.LongestWinStreak);
        Assert.Equal(52, stats.BoxesWon);
        Assert.Equal(60, stats.WinRate);
    }

    [Fact]
    public void Each_difficulty_is_its_own_board_with_every_size_on_it()
    {
        var hard3 = P.DotsAndBoxes("ana", boxes: 5, minute: 1, size: 3);
        var hard5 = P.DotsAndBoxes("ana", boxes: 13, minute: 2, size: 5);
        var easy = P.DotsAndBoxes("ana", boxes: 9, minute: 3, difficulty: Difficulty.Easy);

        Assert.Equal(BoardKey.For(hard3), BoardKey.For(hard5));
        Assert.NotEqual(BoardKey.For(hard3), BoardKey.For(easy));
        Assert.Equal(new BoardKey(GameKind.DotsAndBoxes, Difficulty.Hard, null), BoardKey.For(hard3));
    }

    [Fact]
    public void The_board_ranks_by_wins_then_win_rate()
    {
        var board = new BoardKey(GameKind.DotsAndBoxes, Difficulty.Hard, null);
        var standings = LeaderboardCalculator.Standings(board,
        [
            P.DotsAndBoxes("ana", boxes: 9, minute: 1),
            P.DotsAndBoxes("ana", boxes: 2, minute: 2),
            P.DotsAndBoxes("marko", boxes: 9, minute: 3),
            P.DotsAndBoxes("marko", boxes: 10, minute: 4),
            P.DotsAndBoxes("ivan", boxes: 9, minute: 5)
        ]);

        Assert.Equal(["marko", "ivan", "ana"], standings.Select(s => s.Player));
    }

    [Theory]
    [InlineData("dab.first-win", 9, 4, Difficulty.Easy, true)]
    [InlineData("dab.first-win", 8, 4, Difficulty.Easy, false)]
    [InlineData("dab.chain-master", 13, 5, Difficulty.Hard, true)]
    [InlineData("dab.chain-master", 9, 4, Difficulty.Hard, false)]
    [InlineData("dab.clean-sweep", 9, 3, Difficulty.Easy, true)]
    [InlineData("dab.clean-sweep", 15, 4, Difficulty.Hard, false)]
    public void Achievements(string id, int boxes, int size, Difficulty difficulty, bool unlocked)
    {
        var results = new[] { P.DotsAndBoxes("ana", boxes, minute: 1, size, difficulty) };
        var context = new AchievementContext(results, GameStatsCalculator.For(results));

        var achievement = AchievementCatalog.All.Single(a => a.Key == id);

        Assert.Equal(unlocked, achievement.IsUnlocked(context));
    }
}
