using bateka.games.Domain.Entities;
using bateka.games.Repositories.Tests.Database;
using bateka.games.Shared.Contracts.Games;
using bateka.games.Shared.Contracts.Matches;
using static bateka.games.Repositories.Tests.Database.Rows;

namespace bateka.games.Repositories.Tests;

public sealed class PlayerRepositoryTests(PostgresServer server) : DatabaseTest(server)
{
    [Fact]
    public async Task Everyone_who_played_or_looked_is_known_once()
    {
        await SaveAsync(
            Result(Ana, GameKind.Snake, minute: 1),
            Result(Ana, GameKind.Snake, minute: 2),
            new Player { UserId = Eva },
            Match(MatchStatus.Playing),  // Ana and me
            Match(MatchStatus.Waiting)); // Ana, nobody joined yet

        await using var db = NewContext();
        var known = await new PlayerRepository(db).ListKnownAsync(Ct);

        Assert.Equal([Ana, Eva, Me], known.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task When_the_notes_were_read_is_kept()
    {
        await using (var db = NewContext())
        {
            var players = new PlayerRepository(db);
            Assert.Null(await players.GetAsync(Me, Ct));
            players.Add(new Player { UserId = Me, NotesSeenAt = At(5) });
            await players.SaveChangesAsync(Ct);
        }

        await using var later = NewContext();
        Assert.Equal(At(5), (await new PlayerRepository(later).GetAsync(Me, Ct))!.NotesSeenAt);
    }
}
