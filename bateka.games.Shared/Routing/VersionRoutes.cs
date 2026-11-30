namespace bateka.games.Shared.Routing;

/// <summary>
/// Which build of the API runs. Bateka.UI's account menu calls it through Bateka.BFF
/// (Bateka.UI's own <c>VersionRoutes.Api</c> — keep the two equal).
/// </summary>
public static class VersionRoutes
{
    public const string Version = "api/version";
}
