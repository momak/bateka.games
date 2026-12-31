using System.Text.Json.Serialization;

namespace bateka.games.Shared.Contracts.Stats;

/// <summary>Games against the computer only, every difficulty together. There are no draws.</summary>
/// <param name="BestShots">The fewest shots you won with; null before the first win.</param>
public sealed record BattleshipStatsDto(
    int GamesPlayed, int Wins, int Losses, int CurrentStreak, int LongestWinStreak, int? BestShots)
{
    public static readonly BattleshipStatsDto Empty = new(0, 0, 0, 0, 0, null);

    [JsonIgnore] public int WinRate => GamesPlayed == 0 ? 0 : (int)Math.Round((double)Wins / GamesPlayed * 100);
}
