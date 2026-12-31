using bateka.games.Data;
using bateka.games.Repositories.Tests.Database;
using bateka.games.Shared.Contracts.Games;
using bateka.games.Shared.Contracts.Matches;
using Microsoft.EntityFrameworkCore;

namespace bateka.games.Repositories.Tests;

/// <summary>
/// The API migrates itself on start and doesn't start when that fails, so a mistake here takes the
/// whole site down (every call a 502). The first two need no Docker.
/// </summary>
public sealed class MigrationTests(PostgresServer server) : IAsyncDisposable
{
    private readonly GamesDbContext _noConnection = new GamesDbContextDesignTimeFactory().CreateDbContext([]);

    [Fact]
    public void No_migration_is_missing()
    {
        Assert.False(_noConnection.Database.HasPendingModelChanges(),
            "The entities changed without a migration. Run: dotnet ef migrations add <Name> --project bateka.games.Data");
    }

    [Theory]
    [InlineData(typeof(GameKind))]
    [InlineData(typeof(GameOutcome))]
    [InlineData(typeof(MatchStatus))]
    [InlineData(typeof(MatchEndReason))]
    public void Enum_names_fit_their_column(Type type)
    {
        Assert.All(Enum.GetNames(type), name => Assert.InRange(name.Length, 1, ColumnLengths.EnumName));
    }

    [Fact]
    public async Task All_migrations_run_on_an_empty_server()
    {
        var ct = TestContext.Current.CancellationToken;
        var options = new DbContextOptionsBuilder<GamesDbContext>().UseNpgsql(server.NewDatabase()).Options;
        await using var db = new GamesDbContext(options);

        await db.Database.MigrateAsync(ct);

        Assert.Empty(await db.Database.GetPendingMigrationsAsync(ct));
        Assert.Equal(db.Database.GetMigrations(), await db.Database.GetAppliedMigrationsAsync(ct));
        await db.Database.MigrateAsync(ct); // the next start: nothing to do
    }

    public ValueTask DisposeAsync() => _noConnection.DisposeAsync();
}
