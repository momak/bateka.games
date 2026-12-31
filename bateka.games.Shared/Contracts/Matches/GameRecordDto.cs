using bateka.games.Shared.Contracts.Games;

namespace bateka.games.Shared.Contracts.Matches;

/// <summary>Your online matches against one player in one game.</summary>
public sealed record GameRecordDto(GameKind Game, int Wins, int Losses, int Draws);
