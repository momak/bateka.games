using System.Text.Json;
using bateka.games.Domain.Entities;

namespace bateka.games.Services.Tests.Fakes;

/// <summary>
/// The Matches table: rows as text, so nobody can change one without saving, and a version per row
/// like Postgres' xmin. Every request reads and saves through its own <see cref="FakeMatches"/>.
/// </summary>
public sealed class MatchStore
{
    private readonly Dictionary<Guid, (string Row, int Version)> _rows = [];

    /// <summary>Runs once, just before the next save: what someone else did at the same moment.</summary>
    public Func<Task>? BeforeNextSave { get; set; }

    public IEnumerable<Match> All => _rows.Values.Select(row => Read(row.Row));

    public (string Row, int Version)? Find(Guid id) => _rows.TryGetValue(id, out var row) ? row : null;

    public void Write(Match match) =>
        _rows[match.Id] = (Text(match), (Find(match.Id)?.Version ?? 0) + 1);

    public static string Text(Match match) => JsonSerializer.Serialize(match);

    public static Match Read(string row) => JsonSerializer.Deserialize<Match>(row)!;
}
