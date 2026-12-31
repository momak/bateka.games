using Bateka.Users.Auth;
using bateka.games.Engine;
using bateka.games.Services.GameResults;
using bateka.games.Services.Tests.Fakes;
using bateka.games.Shared.Contracts.Games;
using bateka.games.Shared.Contracts.Results;
using static bateka.games.Services.Tests.Fakes.TestUsers;

namespace bateka.games.Services.Tests.GameResults;

public sealed class GameResultServiceTests
{
    private readonly FakeResults _results = new();
    private readonly ManualClock _clock = new();

    [Fact]
    public async Task The_first_win_is_a_personal_best_and_in_the_stats()
    {
        var response = await RecordAsync(Ana, Minesweeper(GameOutcome.Win, 60_000));

        Assert.True(response.IsPersonalBest);
        Assert.Equal(60_000, response.Stats.Minesweeper.BestMs(Difficulty.Easy));
        Assert.Empty(response.Passed);
    }

    [Fact]
    public async Task Passing_someone_names_them_once()
    {
        await RecordAsync(Ana, Minesweeper(GameOutcome.Win, 60_000));

        Assert.Empty((await RecordAsync(Bo, Minesweeper(GameOutcome.Win, 70_000))).Passed);
        Assert.Equal(["ana"], (await RecordAsync(Bo, Minesweeper(GameOutcome.Win, 50_000))).Passed);
        Assert.Empty((await RecordAsync(Bo, Minesweeper(GameOutcome.Win, 40_000))).Passed); // already ahead
    }

    [Fact]
    public async Task A_slower_win_or_a_loss_is_no_personal_best()
    {
        await RecordAsync(Ana, Minesweeper(GameOutcome.Win, 60_000));

        Assert.False((await RecordAsync(Ana, Minesweeper(GameOutcome.Win, 61_000))).IsPersonalBest);
        Assert.False((await RecordAsync(Ana, Minesweeper(GameOutcome.Loss, 1_000))).IsPersonalBest);
    }

    [Fact]
    public async Task The_result_is_saved_for_the_current_user_at_the_servers_time()
    {
        await RecordAsync(Bo, Minesweeper(GameOutcome.Loss, 5_000));

        var saved = Assert.Single(_results.Saved);
        Assert.Equal(Bo.Id.ToString(), saved.UserId);
        Assert.Equal(_clock.UtcNow, saved.PlayedAt);
    }

    [Theory]
    [InlineData(GameOutcome.Win, true)]
    [InlineData(GameOutcome.Loss, false)]
    public async Task Mastermind_points_are_worked_out_by_the_server(GameOutcome outcome, bool hasPoints)
    {
        await RecordAsync(Ana, new RecordGameResultRequest
        {
            Game = GameKind.Mastermind, Outcome = outcome, Moves = 10, DurationMs = 90_000,
            Columns = 4, Colours = 6, AllowRepeats = true, GuessLimit = 10
        });

        Assert.Equal(hasPoints, Assert.Single(_results.Saved).Score > 0);
    }

    [Fact]
    public async Task Stats_are_only_your_own()
    {
        await RecordAsync(Ana, Minesweeper(GameOutcome.Win, 60_000));

        var bos = await ServiceFor(Bo).GetMineAsync(TestContext.Current.CancellationToken);

        Assert.Equal(0, bos.Minesweeper.GamesPlayed);
    }

    private static RecordGameResultRequest Minesweeper(GameOutcome outcome, int milliseconds) =>
        new() { Game = GameKind.Minesweeper, Outcome = outcome, Difficulty = Difficulty.Easy, DurationMs = milliseconds };

    private async Task<RecordGameResultResponse> RecordAsync(AuthUser player, RecordGameResultRequest request)
    {
        _clock.Advance(TimeSpan.FromMinutes(1));
        return await ServiceFor(player).RecordAsync(request, TestContext.Current.CancellationToken);
    }

    private GameResultService ServiceFor(AuthUser player) =>
        new(_results, Directory(), new FakeCurrentUser(player), _clock);
}
