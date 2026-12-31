using bateka.games.Domain.Entities;
using bateka.games.Services.Abstractions;

namespace bateka.games.Services.Tests.Fakes;

/// <summary>Ana and Bo have played here; Eva has an account but never opened the games.</summary>
public sealed class FakePlayers : IPlayerRepository
{
    private readonly List<Player> _players = [];

    public Task<Player?> GetAsync(string userId, CancellationToken ct) =>
        Task.FromResult(_players.FirstOrDefault(player => player.UserId == userId));

    public Task<IReadOnlyList<string>> ListKnownAsync(CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<string>>([TestUsers.Ana.Id.ToString(), TestUsers.Bo.Id.ToString()]);

    public void Add(Player player) => _players.Add(player);

    public Task SaveChangesAsync(CancellationToken ct) => Task.CompletedTask;
}
