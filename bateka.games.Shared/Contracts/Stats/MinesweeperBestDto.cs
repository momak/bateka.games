using bateka.games.Engine;

namespace bateka.games.Shared.Contracts.Stats;

/// <summary>The fastest win on one board.</summary>
public sealed record MinesweeperBestDto(Difficulty Difficulty, int DurationMs);
