namespace bateka.games.Repositories.Users;

public static class UserListCacheRules
{
    public const string Key = "games:users";

    /// <summary>So a renamed or deleted user can keep the old name for up to a day. New users are read at once.</summary>
    public static readonly TimeSpan Lifetime = TimeSpan.FromHours(24);
}
