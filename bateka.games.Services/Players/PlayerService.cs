using Bateka.Users.Identity;
using Bateka.Users.Names;
using bateka.games.Services.Abstractions;
using bateka.games.Shared.Contracts.Players;

namespace bateka.games.Services.Players;

/// <summary>The players by name: you, and who you can invite to a match.</summary>
public sealed class PlayerService(IPlayerRepository players, UserDirectory directory, ICurrentUser currentUser)
{
    /// <summary>You, with the same name the matches use.</summary>
    public async Task<PlayerDto> GetMeAsync(CancellationToken ct)
    {
        var me = currentUser.UserId;
        return new PlayerDto((await directory.GetNamesAsync([me], ct)).Of(me));
    }

    /// <summary>Everyone who has played here and still has an account, except you.</summary>
    public async Task<IReadOnlyList<PlayerDto>> ListOthersAsync(CancellationToken ct)
    {
        var me = currentUser.UserId;
        var known = await players.ListKnownAsync(ct);
        var names = await directory.GetNamesAsync(known, ct);

        return known
            .Where(id => id != me && names.IsCurrent(id))
            .Select(names.Of)
            .Order(StringComparer.OrdinalIgnoreCase)
            .Select(name => new PlayerDto(name))
            .ToList();
    }
}
