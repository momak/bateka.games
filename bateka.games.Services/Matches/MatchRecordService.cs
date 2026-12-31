using Bateka.Users.Identity;
using Bateka.Users.Names;
using bateka.games.Services.Abstractions;
using bateka.games.Shared.Contracts.Matches;

namespace bateka.games.Services.Matches;

/// <summary>The current user against each player they met online.</summary>
public sealed class MatchRecordService(IMatchRepository matches, UserDirectory directory, ICurrentUser currentUser)
{
    public async Task<IReadOnlyList<OpponentRecordDto>> GetAsync(CancellationToken ct)
    {
        var me = currentUser.UserId;
        var records = MatchRecordCalculator.For(me, await matches.ListFinishedAsync(me, ct));

        // worked out by user id, shown by name
        var names = await directory.GetNamesAsync(records.Select(record => record.Opponent), ct);
        return records.Select(record => record with { Opponent = names.Of(record.Opponent) }).ToList();
    }
}
