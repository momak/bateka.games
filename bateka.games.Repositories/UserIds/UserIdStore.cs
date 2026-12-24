using bateka.games.Data;
using bateka.games.Services.Abstractions;
using bateka.games.Services.UserIds;
using Microsoft.EntityFrameworkCore;

namespace bateka.games.Repositories.UserIds;

/// <summary>Every column that holds a user: results, players, and the five of a match.</summary>
public sealed class UserIdStore(GamesDbContext db) : IUserIdStore
{
    public async Task<IReadOnlyList<string>> GetUserIdsAsync(CancellationToken ct) =>
        await db.GameResults.Select(x => x.UserId)
            .Union(db.Players.Select(x => x.UserId))
            .Union(db.Matches.Select(x => x.CreatorId))
            .Union(db.Matches.Where(x => x.OpponentId != null).Select(x => x.OpponentId!))
            .Union(db.Matches.Where(x => x.InvitedId != null).Select(x => x.InvitedId!))
            .Union(db.Matches.Where(x => x.FirstPlayerId != null).Select(x => x.FirstPlayerId!))
            .Union(db.Matches.Where(x => x.WinnerId != null).Select(x => x.WinnerId!))
            .ToListAsync(ct);

    public async Task<int> ReplaceAsync(IReadOnlyList<UserIdChange> changes, CancellationToken ct)
    {
        var values = 0;
        await using var transaction = await db.Database.BeginTransactionAsync(ct);

        foreach (var (from, to, _) in changes)
        {
            values += await db.GameResults.Where(x => x.UserId == from).ExecuteUpdateAsync(set => set.SetProperty(x => x.UserId, to), ct);
            values += await db.Players.Where(x => x.UserId == from).ExecuteUpdateAsync(set => set.SetProperty(x => x.UserId, to), ct);
            values += await db.Matches.Where(x => x.CreatorId == from).ExecuteUpdateAsync(set => set.SetProperty(x => x.CreatorId, to), ct);
            values += await db.Matches.Where(x => x.OpponentId == from).ExecuteUpdateAsync(set => set.SetProperty(x => x.OpponentId, to), ct);
            values += await db.Matches.Where(x => x.InvitedId == from).ExecuteUpdateAsync(set => set.SetProperty(x => x.InvitedId, to), ct);
            values += await db.Matches.Where(x => x.FirstPlayerId == from).ExecuteUpdateAsync(set => set.SetProperty(x => x.FirstPlayerId, to), ct);
            values += await db.Matches.Where(x => x.WinnerId == from).ExecuteUpdateAsync(set => set.SetProperty(x => x.WinnerId, to), ct);
        }

        await transaction.CommitAsync(ct);
        return values;
    }
}
