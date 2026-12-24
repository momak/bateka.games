using bateka.games.Api.Configuration;
using Microsoft.Extensions.Options;

namespace bateka.games.Api.Identity;

/// <summary>
/// Reads the logged-in user's id from Bateka.BFF's X-Bateka-User-Id header, or
/// falls back to <see cref="ForwardedIdentityOptions.DevelopmentUserId"/> when running without the BFF.
/// Only trustworthy because the API key check runs first — only the BFF can reach this API.
/// </summary>
public sealed class ForwardedUserResolver(IOptions<ForwardedIdentityOptions> options)
{
    private readonly ForwardedIdentityOptions _options = options.Value;

    public bool UsesDevelopmentUser => _options.DevelopmentUserId is not null;

    /// <summary>The user id, or null when the request carries none.</summary>
    public string? Resolve(HttpContext? context)
    {
        var header = context?.Request.Headers[ForwardedIdentityOptions.UserIdHeader].ToString();

        // parsed and written again, so one user is always the same text in the database
        if (!string.IsNullOrWhiteSpace(header))
            return Guid.TryParse(header, out var id) ? id.ToString() : null;

        return _options.DevelopmentUserId?.ToString();
    }
}
