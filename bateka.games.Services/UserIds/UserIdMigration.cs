using bateka.games.Services.Abstractions;
using Microsoft.Extensions.Logging;

namespace bateka.games.Services.UserIds;

/// <summary>
/// Players used to be stored by username; now by their Bateka.Auth user id. Replaces the ones that are still
/// usernames, at startup before any request. Once they're all replaced it finds nothing to do and doesn't
/// call Bateka.Auth, so it can be deleted some day.
///
/// When Bateka.Auth can't be read the app must not start: people would miss their results and matches and
/// begin a second set. Docker restarts it until it works.
/// </summary>
public sealed class UserIdMigration(IUserIdStore store, IAuthUsers auth, ILogger<UserIdMigration> logger)
{
    private const string NotConfigured =
        "There is data stored by username, but AuthUsers isn't configured, so it can't be moved to user ids.";

    private const string NoUsers =
        "Bateka.Auth returned no users at all. Nothing was changed — moving now would take everyone's data away.";

    public async Task RunAsync(CancellationToken ct)
    {
        var usernames = (await store.GetUserIdsAsync(ct)).Where(UserIdChanges.IsUsername).ToList();
        if (usernames.Count == 0) return;

        if (!auth.IsConfigured) throw new InvalidOperationException(NotConfigured);

        var users = await auth.GetAllAsync(ct);
        if (users.Count == 0) throw new InvalidOperationException(NoUsers);

        var changes = UserIdChanges.For(usernames, users);
        var values = await store.ReplaceAsync(changes, ct);

        logger.LogInformation("Players are stored by id now: {Values} values changed, {Known} usernames found in Bateka.Auth",
            values, changes.Count(change => change.IsMoved));

        var setAside = changes.Where(change => !change.IsMoved).Select(change => change.From).ToList();
        if (setAside.Count > 0)
            logger.LogWarning("Not in Bateka.Auth (or a second spelling), kept as \"{Prefix}<name>\": {Usernames}",
                UserIdChanges.FormerPrefix, setAside);
    }
}
