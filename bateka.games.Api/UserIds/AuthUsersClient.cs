using bateka.games.Api.Configuration;
using bateka.games.Services.Abstractions;
using bateka.games.Services.UserIds;
using Microsoft.Extensions.Options;

namespace bateka.games.Api.UserIds;

/// <summary>Reads Bateka.Auth's internal user list over bateka-net.</summary>
public sealed class AuthUsersClient(HttpClient http, IOptions<AuthUsersOptions> options) : IAuthUsers
{
    public const string KeyHeader = "X-Internal-Key";

    private const string UsersPath = "internal/users";

    public bool IsConfigured => options.Value.IsConfigured;

    public async Task<IReadOnlyList<AuthUser>> GetAllAsync(CancellationToken ct) =>
        await http.GetFromJsonAsync<List<AuthUser>>(UsersPath, ct) ?? [];
}
