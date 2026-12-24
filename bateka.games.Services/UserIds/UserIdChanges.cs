namespace bateka.games.Services.UserIds;

/// <summary>Decides what every stored username becomes: the user's id, or a "former:" name nobody can log in as.</summary>
public static class UserIdChanges
{
    /// <summary>
    /// In front of usernames that don't get an id. It keeps their data apart for good: a new user who gets the
    /// same username later must not find it. Same as in Bateka.AI and fit.
    /// </summary>
    public const string FormerPrefix = "former:";

    /// <summary>Still a username, so not handled yet.</summary>
    public static bool IsUsername(string userId) =>
        !Guid.TryParse(userId, out _) && !userId.StartsWith(FormerPrefix, StringComparison.Ordinal);

    /// <summary>
    /// Usernames are matched in any case, like Bateka.Auth does. Should two spellings of one name have data,
    /// only one gets the id — the one written as in Bateka.Auth, else the first. Merging them could clash (a player has
    /// one row).
    /// </summary>
    public static IReadOnlyList<UserIdChange> For(IEnumerable<string> userIds, IEnumerable<AuthUser> users)
    {
        var known = users.ToDictionary(user => user.Username.Trim(), StringComparer.OrdinalIgnoreCase);

        return userIds
            .Where(IsUsername)
            .Distinct()
            .GroupBy(name => name.Trim(), StringComparer.OrdinalIgnoreCase)
            .SelectMany(spellings => ForOneName(spellings, known.GetValueOrDefault(spellings.Key)))
            .ToList();
    }

    private static IEnumerable<UserIdChange> ForOneName(IEnumerable<string> spellings, AuthUser? user)
    {
        var ordered = spellings
            .OrderByDescending(name => name == user?.Username)
            .ThenBy(name => name, StringComparer.Ordinal);

        return ordered.Select((name, index) => user is not null && index == 0
            ? new UserIdChange(name, user.Id.ToString(), IsMoved: true)
            : new UserIdChange(name, FormerPrefix + name, IsMoved: false));
    }
}
