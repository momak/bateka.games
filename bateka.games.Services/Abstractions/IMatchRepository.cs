using bateka.games.Domain.Entities;
using bateka.games.Services.Models;

namespace bateka.games.Services.Abstractions;

public interface IMatchRepository
{
    /// <summary>The match (tracked), or null.</summary>
    Task<Match?> GetAsync(Guid id, CancellationToken ct);

    /// <summary>The user's open matches (waiting, placing fleets, playing), plus their <paramref name="recentFinished"/> latest ended ones (tracked).</summary>
    Task<IReadOnlyList<Match>> ListForUserAsync(string userId, int recentFinished, CancellationToken ct);

    /// <summary>
    /// Ids of matches whose time is up at <paramref name="now"/>: playing (or placing fleets) past their deadline,
    /// or waiting since before <paramref name="invitesCreatedBefore"/>. For the clock.
    /// </summary>
    Task<IReadOnlyList<Guid>> ListDueAsync(DateTime now, DateTime invitesCreatedBefore, CancellationToken ct);

    /// <summary>Every match the user finished, in short. For the records.</summary>
    Task<IReadOnlyList<FinishedMatch>> ListFinishedAsync(string userId, CancellationToken ct);

    void Add(Match match);

    /// <summary>False when someone else changed the match since it was read (the save is dropped).</summary>
    Task<bool> TrySaveChangesAsync(CancellationToken ct);
}
