using bateka.games.Api.Versioning;
using bateka.games.Shared.Routing;
using Microsoft.AspNetCore.Mvc;

namespace bateka.games.Api.Controllers;

/// <summary>Which build of the API runs — shown in the account menu next to the app's own version.</summary>
[ApiController]
public sealed class VersionController : ControllerBase
{
    /// <summary><c>{ "number": "1.0.142", "commit": "a1b2c3d" }</c>.</summary>
    [HttpGet(VersionRoutes.Version)]
    public ActionResult<AppVersionInfo> Get() => Ok(AppVersion.Current);
}
