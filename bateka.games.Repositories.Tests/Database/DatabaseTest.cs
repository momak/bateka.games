using bateka.games.Data;
using Microsoft.EntityFrameworkCore;

namespace bateka.games.Repositories.Tests.Database;

/// <summary>A test with an empty database of its own, made by the real migrations.</summary>
public abstract class DatabaseTest(PostgresServer server) : IAsyncLifetime
{
    private string _connection = string.Empty;

    protected static CancellationToken Ct => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync()
    {
        _connection = server.NewDatabase();

        await using var db = NewContext();
        await db.Database.MigrateAsync(Ct);
    }

    /// <summary>A context like one request gets. Use a new one to read what another saved.</summary>
    protected GamesDbContext NewContext() =>
        new(new DbContextOptionsBuilder<GamesDbContext>().UseNpgsql(_connection).Options);

    /// <summary>Saves these rows through a context of their own.</summary>
    protected async Task SaveAsync(params object[] rows)
    {
        await using var db = NewContext();
        db.AddRange(rows);
        await db.SaveChangesAsync(Ct);
    }

    public ValueTask DisposeAsync()
    {
        GC.SuppressFinalize(this);
        return ValueTask.CompletedTask; // the database goes with the container
    }
}
