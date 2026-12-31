using bateka.games.Engine;

namespace bateka.games.Shared.Contracts.Stats;

/// <param name="BestTimes">One per difficulty won, easiest first.</param>
public sealed record MinesweeperStatsDto(
    int GamesPlayed, int Wins, int Losses, int CurrentStreak, int LongestWinStreak, IReadOnlyList<MinesweeperBestDto> BestTimes)
{
    public static readonly MinesweeperStatsDto Empty = new(0, 0, 0, 0, 0, []);

    /// <summary>The fastest win there in milliseconds; null before the first.</summary>
    public int? BestMs(Difficulty difficulty) => BestTimes.FirstOrDefault(b => b.Difficulty == difficulty)?.DurationMs;
}
