namespace bateka.games.Shared.Contracts.Matches;

/// <summary>You against one other player, over every online match you two finished.</summary>
/// <param name="Wins">Your wins; resigning and running out of time count like any loss.</param>
/// <param name="Games">The same per game, most played first.</param>
public sealed record OpponentRecordDto(
    string Opponent, int Wins, int Losses, int Draws, DateTime LastPlayedAt, IReadOnlyList<GameRecordDto> Games);
