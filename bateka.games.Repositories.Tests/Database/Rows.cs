using bateka.games.Domain.Entities;
using bateka.games.Engine;
using bateka.games.Shared.Contracts.Games;
using bateka.games.Shared.Contracts.Matches;

namespace bateka.games.Repositories.Tests.Database;

/// <summary>Rows for the tests, at chosen minutes.</summary>
public static class Rows
{
    public const string Ana = "ana";
    public const string Me = "me";
    public const string Eva = "eva";

    private static readonly DateTime Start = new(2026, 11, 1, 12, 0, 0, DateTimeKind.Utc);

    public static DateTime At(int minute) => Start.AddMinutes(minute);

    /// <summary>Ana against me, created at <paramref name="minute"/>.</summary>
    public static Match Match(MatchStatus status, int minute = 0, Action<Match>? change = null)
    {
        var match = new Match
        {
            Id = Guid.NewGuid(),
            Game = GameKind.ConnectFour,
            Status = status,
            CreatorId = Ana,
            OpponentId = status == MatchStatus.Waiting ? null : Me,
            FirstPlayerId = status == MatchStatus.Waiting ? null : Ana,
            MoveSeconds = 60,
            CreatedAt = At(minute),
            FinishedAt = status is MatchStatus.Finished or MatchStatus.Cancelled ? At(minute + 1) : null
        };
        change?.Invoke(match);
        return match;
    }

    public static GameResult Result(string userId, GameKind game, int minute, Difficulty? difficulty = null, int? pairs = null) => new()
    {
        Id = Guid.NewGuid(),
        UserId = userId,
        Game = game,
        Outcome = GameOutcome.Win,
        Difficulty = difficulty,
        Pairs = pairs,
        PlayedAt = At(minute)
    };
}
