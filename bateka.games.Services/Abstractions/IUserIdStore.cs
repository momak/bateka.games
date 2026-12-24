using bateka.games.Services.UserIds;

namespace bateka.games.Services.Abstractions;

/// <summary>Who has data, over every column with a user id — for all users, only used by <see cref="UserIdMigration"/>.</summary>
public interface IUserIdStore
{
    Task<IReadOnlyList<string>> GetUserIdsAsync(CancellationToken ct);

    /// <summary>Applies all changes in one transaction: everything or nothing.</summary>
    /// <returns>The number of rows changed.</returns>
    Task<int> ReplaceAsync(IReadOnlyList<UserIdChange> changes, CancellationToken ct);
}
