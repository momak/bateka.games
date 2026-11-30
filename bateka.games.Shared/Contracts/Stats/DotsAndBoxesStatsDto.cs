using System.Text.Json.Serialization;

namespace bateka.games.Shared.Contracts.Stats;

/// <summary>Games against the computer only, every board size and difficulty together.</summary>
/// <param name="BoxesWon">Your boxes over all games.</param>
public sealed record DotsAndBoxesStatsDto(
    int GamesPlayed, int Wins, int Losses, int Draws, int CurrentStreak, int LongestWinStreak, int BoxesWon)
{
    public static readonly DotsAndBoxesStatsDto Empty = new(0, 0, 0, 0, 0, 0, 0);

    [JsonIgnore] public int WinRate => GamesPlayed == 0 ? 0 : (int)Math.Round((double)Wins / GamesPlayed * 100);
}
