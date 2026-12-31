using Bateka.Users.Names;
using bateka.games.Domain.Entities;
using bateka.games.Shared.Contracts.Matches;

namespace bateka.games.Services.Matches;

public static class MatchMapper
{
    /// <summary>One dto per person it concerns, by user id: in Battleship each may see something else.</summary>
    public static IReadOnlyDictionary<string, MatchDto> ViewsOf(Match match, UserNames names) =>
        MatchPlayers.UserIds(match).ToDictionary(userId => userId, userId => ToDto(match, names, userId));

    /// <summary>The match as <paramref name="viewerId"/> may see it, with names instead of user ids.</summary>
    public static MatchDto ToDto(Match match, UserNames names, string viewerId) => new()
    {
        Id = match.Id,
        Game = match.Game,
        BoardSize = match.BoardSize,
        Status = match.Status,
        Creator = names.Of(match.CreatorId),
        Opponent = names.OfOrNull(match.OpponentId),
        Invited = names.OfOrNull(match.InvitedId),
        FirstPlayer = names.OfOrNull(match.FirstPlayerId),
        PlayerToMove = names.OfOrNull(MatchPlayers.ToMove(match)),
        Battleship = BattleshipViews.For(match, viewerId),
        Moves = [.. match.Moves],
        MoveSeconds = match.MoveSeconds,
        MoveDeadline = match.MoveDeadline,
        Winner = names.OfOrNull(match.WinnerId),
        EndReason = match.EndReason,
        RematchId = match.RematchId,
        CreatedAt = match.CreatedAt,
        StartedAt = match.StartedAt,
        FinishedAt = match.FinishedAt
    };
}
