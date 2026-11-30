using bateka.games.Api.Versioning;

namespace bateka.games.Api.Stats;

/// <summary>
/// What /internal/stats answers. <see cref="Version"/> lets Bateka.Healthchecks show which build
/// runs (and whether Watchtower deployed the latest one).
/// </summary>
public sealed record InternalStatsResponse(DateTime GeneratedUtc, IReadOnlyList<InternalStat> Stats, AppVersionInfo Version);
