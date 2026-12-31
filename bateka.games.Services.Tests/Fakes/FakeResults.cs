using bateka.games.Domain.Entities;
using bateka.games.Services.Abstractions;
using bateka.games.Services.Boards;
using bateka.games.Shared.Contracts.Games;

namespace bateka.games.Services.Tests.Fakes;

public sealed class FakeResults : IGameResultRepository
{
    public List<GameResult> Saved { get; } = [];

    public Task<IReadOnlyList<GameResult>> ListForUserAsync(string userId, CancellationToken ct) => List(r => r.UserId == userId);

    public Task<IReadOnlyList<GameResult>> ListForBoardAsync(BoardKey board, CancellationToken ct) => List(board.Contains);

    public Task<IReadOnlyList<GameResult>> ListForGamesAsync(IReadOnlyCollection<GameKind> games, CancellationToken ct) =>
        List(r => games.Contains(r.Game));

    public Task<IReadOnlyList<GameResult>> ListAllAsync(CancellationToken ct) => List(_ => true);

    public void Add(GameResult result) => Saved.Add(result);

    public Task SaveChangesAsync(CancellationToken ct) => Task.CompletedTask;

    private Task<IReadOnlyList<GameResult>> List(Func<GameResult, bool> which) =>
        Task.FromResult<IReadOnlyList<GameResult>>(Saved.Where(which).OrderBy(r => r.PlayedAt).ToList());
}
