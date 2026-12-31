using Bateka.Users.Auth;
using Bateka.Users.Identity;

namespace bateka.games.Services.Tests.Fakes;

public sealed class FakeCurrentUser(AuthUser user) : ICurrentUser
{
    public string UserId => user.Id.ToString();

    public string? UserIdOrNull => UserId;
}
