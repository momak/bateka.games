using bateka.games.Repositories.Tests.Database;
using DotNet.Testcontainers.Builders;
using Npgsql;
using Testcontainers.PostgreSql;

[assembly: AssemblyFixture(typeof(PostgresServer))]

namespace bateka.games.Repositories.Tests.Database;

/// <summary>
/// One Postgres container for the whole test run, thrown away afterwards. Every test gets its own
/// database in it (<see cref="DatabaseTest"/>), so tests can't disturb each other.
/// </summary>
public sealed class PostgresServer : IAsyncLifetime
{
    /// <summary>The version the NAS runs.</summary>
    private const string Image = "postgres:19";

    /// <summary>Set by GitHub Actions: there a missing Docker must fail, not quietly skip.</summary>
    private const string CiVariable = "CI";

    private PostgreSqlContainer? _container;
    private string? _whyNot;

    private static bool IsCi => Environment.GetEnvironmentVariable(CiVariable) is not null;

    public async ValueTask InitializeAsync()
    {
        try
        {
            _container = new PostgreSqlBuilder(Image).Build();
            await _container.StartAsync();
        }
        catch (DockerUnavailableException) when (!IsCi)
        {
            _whyNot = "Docker isn't running: start Docker Desktop to run the Postgres tests.";
        }
    }

    /// <summary>The connection string of a database that doesn't exist yet: migrating creates it.</summary>
    public string NewDatabase()
    {
        Assert.SkipWhen(_whyNot is not null, _whyNot ?? string.Empty);

        return new NpgsqlConnectionStringBuilder(_container!.GetConnectionString())
        {
            Database = $"test_{Guid.NewGuid():N}",
            Pooling = false // a pool per database would keep connections open until the server runs out
        }.ConnectionString;
    }

    public async ValueTask DisposeAsync()
    {
        if (_container is not null) await _container.DisposeAsync();
    }
}
