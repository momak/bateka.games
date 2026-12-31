using bateka.games.Domain.Entities;
using bateka.games.Repositories.Tests.Database;
using bateka.games.Services.Models;
using bateka.games.Shared.Contracts.Games;
using bateka.games.Shared.Contracts.Matches;
using static bateka.games.Repositories.Tests.Database.Rows;

namespace bateka.games.Repositories.Tests;

public sealed class MatchRepositoryTests(PostgresServer server) : DatabaseTest(server)
{
    private const int Many = 20;

    [Fact]
    public async Task A_match_comes_back_as_it_was_saved()
    {
        var saved = Match(MatchStatus.Finished, change: m =>
        {
            m.Game = GameKind.Battleship;
            m.InvitedId = Me;
            m.Moves = [3, 99, 0];
            m.CreatorFleet = [0, 110, 20, 30, 40];
            m.WinnerId = Ana;
            m.EndReason = MatchEndReason.FleetsNotPlaced; // the longest name
            m.RematchId = Guid.NewGuid();
            m.StartedAt = At(1);
            m.MoveDeadline = At(2);
        });
        await SaveAsync(saved);

        var read = await ReadAsync(saved.Id);

        Assert.Equivalent(saved, read, strict: true);
        Assert.Null(read.OpponentFleet);
    }

    [Fact]
    public async Task A_new_move_list_is_saved()
    {
        var id = await SavedAsync(Match(MatchStatus.Playing));

        await using (var db = NewContext())
        {
            var matches = new MatchRepository(db);
            var match = (await matches.GetAsync(id, Ct))!;
            match.Moves = [.. match.Moves, 4];
            Assert.True(await matches.TrySaveChangesAsync(Ct));
            match.Moves = [.. match.Moves, 5];
            Assert.True(await matches.TrySaveChangesAsync(Ct)); // the row's new version is known after a save
        }

        Assert.Equal([4, 5], (await ReadAsync(id)).Moves);
    }

    [Fact]
    public async Task Saving_over_someone_elses_change_is_refused_and_can_be_retried()
    {
        var id = await SavedAsync(Match(MatchStatus.Placing));
        await using var anasDb = NewContext();
        await using var myDb = NewContext();
        var (anas, mine) = (new MatchRepository(anasDb), new MatchRepository(myDb));
        (await anas.GetAsync(id, Ct))!.CreatorFleet = [1];
        (await mine.GetAsync(id, Ct))!.OpponentFleet = [2];

        Assert.True(await anas.TrySaveChangesAsync(Ct));
        Assert.False(await mine.TrySaveChangesAsync(Ct));

        var again = (await mine.GetAsync(id, Ct))!;
        Assert.Equal([1], again.CreatorFleet); // what Ana saved
        again.OpponentFleet = [2];
        Assert.True(await mine.TrySaveChangesAsync(Ct));
        var stored = await ReadAsync(id);
        Assert.Equal([1], stored.CreatorFleet);
        Assert.Equal([2], stored.OpponentFleet);
    }

    [Fact]
    public async Task Of_many_joining_at_once_exactly_one_gets_the_seat()
    {
        var id = await SavedAsync(Match(MatchStatus.Waiting));
        var requests = Enumerable.Range(0, Many).Select(_ => NewContext()).ToList();
        var seats = new List<Match>();
        foreach (var db in requests) seats.Add((await new MatchRepository(db).GetAsync(id, Ct))!);

        // everyone has read it as open; now they all save at once
        var joined = await Task.WhenAll(requests.Select(async (db, i) =>
        {
            seats[i].OpponentId = $"player {i}";
            seats[i].Status = MatchStatus.Playing;
            return await new MatchRepository(db).TrySaveChangesAsync(Ct) ? seats[i].OpponentId : null;
        }));

        Assert.Equal((await ReadAsync(id)).OpponentId, Assert.Single(joined, player => player is not null));
        foreach (var db in requests) await db.DisposeAsync();
    }

    [Fact]
    public async Task Your_list_has_every_open_match_then_the_latest_ended_ones()
    {
        var playing = Match(MatchStatus.Playing, minute: 3);
        var placing = Match(MatchStatus.Placing, minute: 2);
        var invite = Match(MatchStatus.Waiting, minute: 1, m => m.InvitedId = Me);
        var newest = Match(MatchStatus.Cancelled, minute: 12);
        var older = Match(MatchStatus.Finished, minute: 11);
        var oldest = Match(MatchStatus.Finished, minute: 10);
        var notMine = Match(MatchStatus.Playing, minute: 1, m => m.OpponentId = Eva);
        var someonesOpenInvite = Match(MatchStatus.Waiting, minute: 1);
        await SaveAsync(oldest, playing, newest, notMine, invite, older, placing, someonesOpenInvite);

        await using var db = NewContext();
        var mine = await new MatchRepository(db).ListForUserAsync(Me, recentFinished: 2, Ct);

        Assert.Equal([invite.Id, placing.Id, playing.Id, newest.Id, older.Id], mine.Select(m => m.Id));
    }

    [Fact]
    public async Task The_clock_finds_exactly_what_is_due()
    {
        var latePlaying = Match(MatchStatus.Playing, change: m => m.MoveDeadline = At(10));
        var latePlacing = Match(MatchStatus.Placing, change: m => m.MoveDeadline = At(9));
        var oldInvite = Match(MatchStatus.Waiting, minute: 1);
        await SaveAsync(latePlaying, latePlacing, oldInvite,
            Match(MatchStatus.Playing, change: m => m.MoveDeadline = At(11)),
            Match(MatchStatus.Waiting, minute: 2),
            Match(MatchStatus.Finished, change: m => m.MoveDeadline = At(1)));

        await using var db = NewContext();
        var due = await new MatchRepository(db).ListDueAsync(now: At(10), invitesCreatedBefore: At(1), Ct);

        Assert.Equal(new[] { latePlaying.Id, latePlacing.Id, oldInvite.Id }.Order(), due.Order());
    }

    [Fact]
    public async Task Records_read_your_finished_matches_from_either_seat()
    {
        await SaveAsync(
            Match(MatchStatus.Finished, minute: 1, m => m.WinnerId = Me),
            Match(MatchStatus.Finished, minute: 2, m => (m.CreatorId, m.OpponentId) = (Me, Eva)),
            Match(MatchStatus.Finished, minute: 3, m => m.OpponentId = Eva),
            Match(MatchStatus.Cancelled, minute: 4),
            Match(MatchStatus.Playing, minute: 5));

        await using var db = NewContext();
        var finished = await new MatchRepository(db).ListFinishedAsync(Me, Ct);

        Assert.Equal(
            [
                new FinishedMatch(GameKind.ConnectFour, Ana, Me, Me, At(2)),
                new FinishedMatch(GameKind.ConnectFour, Me, Eva, null, At(3))
            ],
            finished.OrderBy(m => m.FinishedAt));
    }

    private async Task<Guid> SavedAsync(Match match)
    {
        await SaveAsync(match);
        return match.Id;
    }

    private async Task<Match> ReadAsync(Guid id)
    {
        await using var db = NewContext();
        return (await new MatchRepository(db).GetAsync(id, Ct))!;
    }
}
