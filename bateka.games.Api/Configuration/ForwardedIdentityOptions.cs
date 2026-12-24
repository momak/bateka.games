namespace bateka.games.Api.Configuration;

/// <summary>
/// Who the caller is. Behind Bateka.BFF that's the X-Bateka-User-Id header; running locally without
/// the BFF there's no header, so <see cref="DevelopmentUserId"/> stands in. Bound from "Identity" —
/// set it in appsettings.Development.json only, never in Docker.
/// </summary>
public sealed class ForwardedIdentityOptions
{
    public const string SectionName = "Identity";

    /// <summary>
    /// Header Bateka.BFF sets (its ForwardedIdentity.UserIdHeader): the user's permanent id in Bateka.Auth.
    /// Usernames can change hands, ids can't.
    /// </summary>
    public const string UserIdHeader = "X-Bateka-User-Id";

    /// <summary>Used when the header is missing. Empty = the request is refused (401).</summary>
    public Guid? DevelopmentUserId { get; init; }
}
