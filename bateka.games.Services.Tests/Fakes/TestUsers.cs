using Bateka.Users.Auth;
using Bateka.Users.Caching;
using Bateka.Users.Names;
using Microsoft.Extensions.Logging.Abstractions;

namespace bateka.games.Services.Tests.Fakes;

/// <summary>Three users and the real Bateka.Users directory that turns their ids into names.</summary>
public sealed class TestUsers : IAuthUsers
{
    public static readonly AuthUser Ana = new(Guid.Parse("11111111-1111-1111-1111-111111111111"), "ana");
    public static readonly AuthUser Bo = new(Guid.Parse("22222222-2222-2222-2222-222222222222"), "Bo");
    public static readonly AuthUser Eva = new(Guid.Parse("33333333-3333-3333-3333-333333333333"), "eva");

    private static readonly IReadOnlyList<AuthUser> All = [Ana, Bo, Eva];

    public bool IsConfigured => true;

    public Task<IReadOnlyList<AuthUser>> GetAllAsync(CancellationToken ct) => Task.FromResult(All);

    public static AuthUser Named(string? username) => All.Single(user => user.Username == username);

    public static UserDirectory Directory() =>
        new(new MemoryUserListCache(TimeProvider.System), new TestUsers(), new UserLookupGate(TimeProvider.System), NullLogger<UserDirectory>.Instance);
}
