using bateka.games.Domain.Entities;
using bateka.games.Services.Abstractions;
using bateka.games.Services.Models;
using bateka.games.Shared.Contracts.Matches;

namespace bateka.games.Services.Tests.Fakes;

/// <summary>
/// One request's view of the <see cref="MatchStore"/>, behaving like the EF repository: it tracks what
/// it read, saves only what changed, and refuses to save over a row someone else changed meanwhile.
/// </summary>
public sealed class FakeMatches(MatchStore store) : IMatchRepository
{
    private readonly Dictionary<Guid, (Match Match, string Original, int Version)> _tracked = [];

    public Task<Match?> GetAsync(Guid id, CancellationToken ct) => Task.FromResult(Track(id));

    public Task<IReadOnlyList<Match>> ListForUserAsync(string userId, int recentFinished, CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<Match>>(store.All
            .Where(match => match.CreatorId == userId || match.OpponentId == userId || match.InvitedId == userId)
            .Select(match => Track(match.Id)!)
            .ToList());

    public Task<IReadOnlyList<Guid>> ListDueAsync(DateTime now, DateTime invitesCreatedBefore, CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<Guid>>(store.All
            .Where(match => match.MoveDeadline <= now
                            || (match.Status == MatchStatus.Waiting && match.CreatedAt <= invitesCreatedBefore))
            .Select(match => match.Id)
            .ToList());

    public Task<IReadOnlyList<FinishedMatch>> ListFinishedAsync(string userId, CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<FinishedMatch>>(store.All
            .Where(match => match.Status == MatchStatus.Finished && (match.CreatorId == userId || match.OpponentId == userId))
            .Select(match => new FinishedMatch(match.Game, match.CreatorId, match.OpponentId!, match.WinnerId, match.FinishedAt!.Value))
            .ToList());

    public void Add(Match match) => _tracked[match.Id] = (match, string.Empty, 0);

    public async Task<bool> TrySaveChangesAsync(CancellationToken ct)
    {
        if (store.BeforeNextSave is { } meanwhile)
        {
            store.BeforeNextSave = null;
            await meanwhile();
        }

        var changed = _tracked.Values.Where(row => MatchStore.Text(row.Match) != row.Original).ToList();
        if (changed.Any(row => (store.Find(row.Match.Id)?.Version ?? 0) != row.Version))
        {
            _tracked.Clear();
            return false;
        }

        foreach (var row in changed)
        {
            store.Write(row.Match);
            _tracked.Remove(row.Match.Id);
            TrackAs(row.Match);
        }

        return true;
    }

    private Match? Track(Guid id)
    {
        if (_tracked.TryGetValue(id, out var tracked)) return tracked.Match;
        if (store.Find(id) is not { } stored) return null;

        var match = MatchStore.Read(stored.Row);
        TrackAs(match);
        return match;
    }

    private void TrackAs(Match match)
    {
        var (row, version) = store.Find(match.Id)!.Value;
        _tracked[match.Id] = (match, row, version);
    }
}
