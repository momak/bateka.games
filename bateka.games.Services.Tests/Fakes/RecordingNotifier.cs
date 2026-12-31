using bateka.games.Services.Abstractions;
using bateka.games.Shared.Contracts.Matches;

namespace bateka.games.Services.Tests.Fakes;

/// <summary>Keeps every push: who got what.</summary>
public sealed class RecordingNotifier : IMatchNotifier
{
    public List<(string UserId, MatchDto Match)> Pushes { get; } = [];

    public Task MatchChangedAsync(Guid matchId, IReadOnlyDictionary<string, MatchDto> views, CancellationToken ct)
    {
        Pushes.AddRange(views.Select(view => (view.Key, view.Value)));
        return Task.CompletedTask;
    }
}
