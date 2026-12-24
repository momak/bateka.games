using bateka.games.Domain.Entities;
using bateka.games.Services.Users;
using bateka.games.Shared.Contracts.Matches;

namespace bateka.games.Services.Matches;

public static class MatchMapper
{
    /// <summary>The match as sent to the players: names instead of user ids.</summary>
    public static MatchDto ToDto(Match match, PlayerNames names) => new()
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
