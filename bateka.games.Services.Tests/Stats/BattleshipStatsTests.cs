using bateka.games.Engine;
using bateka.games.Services.Achievements;
using bateka.games.Services.Boards;
using bateka.games.Services.Stats;
using bateka.games.Shared.Contracts.Games;
using P = bateka.games.Services.Tests.TestData.Players;

namespace bateka.games.Services.Tests.Stats;

public sealed class BattleshipStatsTests
{
    [Fact]
    public void Stats_count_wins_losses_streaks_and_the_fewest_winning_shots()
    {
        var stats = GameStatsCalculator.For(
        [
            P.Battleship("ana", GameOutcome.Win, shots: 60, minute: 1),
            P.Battleship("ana", GameOutcome.Win, shots: 52, minute: 2),
            P.Battleship("ana", GameOutcome.Loss, shots: 20, minute: 3), // fewer shots, but lost
            P.Battleship("ana", GameOutcome.Win, shots: 71, minute: 4)
        ]).Battleship;

        Assert.Equal(4, stats.GamesPlayed);
        Assert.Equal(3, stats.Wins);
        Assert.Equal(1, stats.Losses);
        Assert.Equal(1, stats.CurrentStreak);
        Assert.Equal(2, stats.LongestWinStreak);
        Assert.Equal(52, stats.BestShots);
        Assert.Equal(75, stats.WinRate);
    }

    [Fact]
    public void Without_a_win_there_is_no_best()
    {
        Assert.Null(GameStatsCalculator.For([]).Battleship.BestShots);
        Assert.Null(GameStatsCalculator.For([P.Battleship("ana", GameOutcome.Loss, shots: 30, minute: 1)]).Battleship.BestShots);
    }

    [Fact]
    public void Each_difficulty_is_its_own_board()
    {
        var hard = P.Battleship("ana", GameOutcome.Win, shots: 50, minute: 1);
        var easy = P.Battleship("ana", GameOutcome.Win, shots: 50, minute: 2, Difficulty.Easy);

        Assert.Equal(new BoardKey(GameKind.Battleship, Difficulty.Hard, null), BoardKey.For(hard));
        Assert.NotEqual(BoardKey.For(hard), BoardKey.For(easy));
    }

    [Theory]
    [InlineData("bs.first-win", GameOutcome.Win, 80, Difficulty.Easy, true)]
    [InlineData("bs.first-win", GameOutcome.Loss, 80, Difficulty.Easy, false)]
    [InlineData("bs.sharpshooter", GameOutcome.Win, 45, Difficulty.Easy, true)]
    [InlineData("bs.sharpshooter", GameOutcome.Win, 46, Difficulty.Hard, false)]
    [InlineData("bs.sharpshooter", GameOutcome.Loss, 20, Difficulty.Hard, false)]
    [InlineData("bs.admiral", GameOutcome.Win, 80, Difficulty.Hard, true)]
    [InlineData("bs.admiral", GameOutcome.Win, 80, Difficulty.Medium, false)]
    public void Achievements(string key, GameOutcome outcome, int shots, Difficulty difficulty, bool unlocked)
    {
        var results = new[] { P.Battleship("ana", outcome, shots, minute: 1, difficulty) };
        var context = new AchievementContext(results, GameStatsCalculator.For(results));

        Assert.Equal(unlocked, AchievementCatalog.All.Single(a => a.Key == key).IsUnlocked(context));
    }
}
