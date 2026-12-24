using bateka.games.Services.UserIds;

namespace bateka.games.Services.Users;

/// <summary>
/// From stored user ids to the names people see, and back. The API works with ids everywhere and only turns
/// them into names in its answers.
/// </summary>
public sealed class PlayerNames(IReadOnlyCollection<AuthUser> users)
{
    private readonly Dictionary<string, string> _byId = users.ToDictionary(user => user.Id.ToString(), user => user.Username);

    /// <summary>The username, or a nickname when the user isn't in Bateka.Auth (any more).</summary>
    public string Of(string userId) => _byId.GetValueOrDefault(userId) ?? Nicknames.For(userId);

    public string? OfOrNull(string? userId) => userId is null ? null : Of(userId);

    /// <summary>Has an account — others can't be invited.</summary>
    public bool IsCurrent(string userId) => _byId.ContainsKey(userId);

    /// <summary>The user with this name (any case), or null.</summary>
    public string? IdOf(string username) =>
        users.FirstOrDefault(user => string.Equals(user.Username, username, StringComparison.OrdinalIgnoreCase))?.Id.ToString();
}
