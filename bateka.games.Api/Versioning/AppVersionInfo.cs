namespace bateka.games.Api.Versioning;

/// <summary>
/// The running build: the version number CI stamped (<c>1.0.142</c>) and the short commit
/// (<c>a1b2c3d</c>, the same as the image's <c>:sha-</c> tag). JSON shape of <c>GET api/version</c>,
/// which Bateka.UI reads with its own copy of this record — keep the two in step.
/// </summary>
public sealed record AppVersionInfo(string Number, string? Commit)
{
    public const string Unknown = "unknown";

    private const char MetadataSeparator = '+';
    private const int ShortCommitLength = 7;

    /// <summary>
    /// Reads the informational version: <c>1.0.142+a1b2c3d4e5…</c> (CI) or <c>1.0.0-local+…</c>
    /// (Visual Studio adds the local commit). Anything after the <c>+</c> is the commit.
    /// </summary>
    public static AppVersionInfo Parse(string? informationalVersion)
    {
        if (string.IsNullOrWhiteSpace(informationalVersion)) return new(Unknown, null);

        var separator = informationalVersion.IndexOf(MetadataSeparator);
        if (separator < 0) return new(informationalVersion, null);

        var number = informationalVersion[..separator];
        var commit = informationalVersion[(separator + 1)..];

        return new(number, commit.Length == 0 ? null : commit[..Math.Min(commit.Length, ShortCommitLength)]);
    }

    /// <summary><c>1.0.142 · a1b2c3d</c>, or just the number when there's no commit.</summary>
    public override string ToString() => Commit is null ? Number : $"{Number} · {Commit}";
}
