namespace bateka.games.Shared.Matches;

/// <summary>The clock of online matches.</summary>
public static class MatchLimits
{
    public const int OneMinute = 60;
    public const int FiveMinutes = 5 * 60;
    public const int OneDay = 24 * 60 * 60;

    /// <summary>Time per move, picked when the match is created.</summary>
    public static readonly IReadOnlyList<int> MoveSecondsOptions = [OneMinute, FiveMinutes, OneDay];

    /// <summary>
    /// Battleship: time to place the fleets, both players at once. At least two minutes, because a
    /// minute is short when you move ships around.
    /// </summary>
    public static int PlacingSeconds(int moveSeconds) => Math.Max(moveSeconds, 2 * OneMinute);

    /// <summary>An invite nobody joins is cancelled after this.</summary>
    public static readonly TimeSpan InviteLifetime = TimeSpan.FromHours(24);

    /// <summary>Longest username a direct invite may name (the database column's length).</summary>
    public const int MaxUsernameLength = 256;

    /// <summary>How many finished matches "my matches" lists besides the open ones.</summary>
    public const int RecentFinished = 20;
}
