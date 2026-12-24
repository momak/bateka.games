using bateka.games.Services.UserIds;

namespace bateka.games.Services.Abstractions;

/// <summary>Bateka.Auth's list of users (implemented in the Api). The names to show for the stored user ids.</summary>
public interface IAuthUsers
{
    /// <summary>False in local development without Bateka.Auth.</summary>
    bool IsConfigured { get; }

    Task<IReadOnlyList<AuthUser>> GetAllAsync(CancellationToken ct);
}
