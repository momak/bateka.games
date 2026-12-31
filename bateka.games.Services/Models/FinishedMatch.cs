using bateka.games.Shared.Contracts.Games;

namespace bateka.games.Services.Models;

/// <summary>What the records need of a finished match — without its moves and fleets.</summary>
/// <param name="WinnerId">Null for a draw.</param>
public sealed record FinishedMatch(GameKind Game, string CreatorId, string OpponentId, string? WinnerId, DateTime FinishedAt);
