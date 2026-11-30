using System.Reflection;

namespace bateka.games.Api.Versioning;

/// <summary>
/// The version of the running API, stamped at publish time by the Dockerfile
/// (<c>-p:BuildNumber=&lt;run_number&gt; -p:SourceRevisionId=&lt;commit&gt;</c>, see Directory.Build.props).
/// </summary>
public static class AppVersion
{
    public static AppVersionInfo Current { get; } = AppVersionInfo.Parse(
        Assembly.GetEntryAssembly()?
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
            .InformationalVersion);
}
