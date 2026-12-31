using bateka.games.Services.Models;
using bateka.games.Shared.Contracts.Matches;

namespace bateka.games.Services.Matches;

/// <summary>
/// One user's head-to-head records, worked out from their finished matches every time — like every
/// stat here, nothing is counted up in the database. Pure; the opponents are still user ids.
/// </summary>
public static class MatchRecordCalculator
{
    /// <summary>One per opponent, whoever they met last first.</summary>
    public static IReadOnlyList<OpponentRecordDto> For(string me, IEnumerable<FinishedMatch> finished) =>
        finished
            .GroupBy(match => match.CreatorId == me ? match.OpponentId : match.CreatorId)
            .Select(matches => Against(matches.Key, me, matches.ToList()))
            .OrderByDescending(record => record.LastPlayedAt)
            .ToList();

    private static OpponentRecordDto Against(string opponent, string me, List<FinishedMatch> matches)
    {
        var games = matches
            .GroupBy(match => match.Game)
            .OrderByDescending(game => game.Count())
            .ThenBy(game => game.Key)
            .Select(game => new GameRecordDto(
                game.Key,
                Wins: game.Count(match => match.WinnerId == me),
                Losses: game.Count(match => match.WinnerId == opponent),
                Draws: game.Count(match => match.WinnerId is null)))
            .ToList();

        return new OpponentRecordDto(
            opponent, games.Sum(g => g.Wins), games.Sum(g => g.Losses), games.Sum(g => g.Draws),
            matches.Max(match => match.FinishedAt), games);
    }
}
