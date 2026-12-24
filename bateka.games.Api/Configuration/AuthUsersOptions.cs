namespace bateka.games.Api.Configuration;

/// <summary>
/// Bateka.Auth's internal user list (GET /internal/users), for the names shown on boards and in matches.
/// Bound from "AuthUsers"; in Docker AuthUsers__BaseUrl and AuthUsers__Key.
/// </summary>
public sealed class AuthUsersOptions
{
    public const string SectionName = "AuthUsers";

    /// <summary>A shorter key was almost certainly truncated — fail at startup instead.</summary>
    public const int MinimumKeyLength = 16;

    public string BaseUrl { get; init; } = string.Empty;

    /// <summary>This app's key: InternalApi:Keys:games in Bateka.Auth.</summary>
    public string Key { get; init; } = string.Empty;

    /// <summary>False in local development without Bateka.Auth.</summary>
    public bool IsConfigured => !string.IsNullOrWhiteSpace(BaseUrl) && !string.IsNullOrWhiteSpace(Key);
}
