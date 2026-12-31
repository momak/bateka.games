using Bateka.Users.Auth;
using bateka.games.Services.Matches;
using bateka.games.Services.Results;
using bateka.games.Shared.Contracts.Games;
using bateka.games.Shared.Contracts.Matches;
using bateka.games.Shared.Matches;

namespace bateka.games.Services.Tests.Fakes;

/// <summary>
/// Everything around <see cref="MatchService"/> for a test. <see cref="As"/> gives the service as one
/// user's request gets it: a new one every time, over the same stored matches.
/// </summary>
public sealed class MatchTable
{
    public MatchStore Store { get; } = new();

    public RecordingNotifier Notifier { get; } = new();

    public ManualClock Clock { get; } = new();

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public MatchService As(AuthUser user) =>
        new(new FakeMatches(Store), new FakePlayers(), Notifier, TestUsers.Directory(), new FakeCurrentUser(user), Clock);

    public MatchRecordService RecordsOf(AuthUser user) =>
        new(new FakeMatches(Store), TestUsers.Directory(), new FakeCurrentUser(user));

    public MatchClockService ClockService() => new(new FakeMatches(Store), Notifier, TestUsers.Directory(), Clock);

    /// <summary>Ana's invite: for anyone, or for <paramref name="opponent"/> only.</summary>
    public Task<ServiceResult<MatchDto>> InviteAsync(GameKind game = GameKind.TicTacToe, string? opponent = null, int? boardSize = null) =>
        As(TestUsers.Ana).CreateAsync(
            new CreateMatchRequest { Game = game, BoardSize = boardSize, MoveSeconds = MatchLimits.OneMinute, Opponent = opponent }, Ct);

    /// <summary>Ana against Bo, who just joined. Who moves first is random: see PlayerToMove.</summary>
    public async Task<MatchDto> StartAsync(GameKind game = GameKind.TicTacToe, int? boardSize = null)
    {
        var invite = Ok(await InviteAsync(game, boardSize: boardSize));
        return Ok(await As(TestUsers.Bo).JoinAsync(invite.Id, Ct));
    }

    /// <summary>Whoever's turn it is plays <paramref name="move"/>.</summary>
    public async Task<MatchDto> PlayAsync(MatchDto match, int move) =>
        Ok(await MoveAsync(match, TestUsers.Named(match.PlayerToMove), move));

    public Task<ServiceResult<MatchDto>> MoveAsync(MatchDto match, AuthUser player, int move) =>
        As(player).MoveAsync(match.Id, new MakeMoveRequest { Move = move }, Ct);

    /// <summary>The player to move wins Tic Tac Toe with the top row.</summary>
    public async Task<MatchDto> PlayToTheEndAsync(MatchDto match)
    {
        foreach (var square in new[] { 0, 3, 1, 4, 2 }) match = await PlayAsync(match, square);
        return match;
    }

    /// <summary>The player across the table from the one to move.</summary>
    public static AuthUser NotToMove(MatchDto match) =>
        match.PlayerToMove == TestUsers.Ana.Username ? TestUsers.Bo : TestUsers.Ana;

    public static MatchDto Ok(ServiceResult<MatchDto> result)
    {
        Assert.Null(result.Error);
        return result.Value!;
    }

    public static void Refused(ServiceStatus status, string message, ServiceResult<MatchDto> result) =>
        Assert.Equal(new ServiceError(status, message), result.Error);
}
