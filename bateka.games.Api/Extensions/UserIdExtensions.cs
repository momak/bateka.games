using bateka.games.Api.Configuration;
using bateka.games.Api.UserIds;
using bateka.games.Services.Abstractions;
using bateka.games.Services.UserIds;
using bateka.games.Services.Users;
using Microsoft.Extensions.Options;

namespace bateka.games.Api.Extensions;

public static class UserIdExtensions
{
    private static readonly TimeSpan AuthTimeout = TimeSpan.FromSeconds(15);

    /// <summary>Bateka.Auth's user list: the names for the stored ids, and once the ids for the names older versions stored.</summary>
    public static IServiceCollection AddGamesUserIds(this IServiceCollection services)
    {
        services.AddOptions<AuthUsersOptions>()
            .BindConfiguration(AuthUsersOptions.SectionName)
            .Validate(options => string.IsNullOrWhiteSpace(options.Key) || options.Key.Length >= AuthUsersOptions.MinimumKeyLength,
                $"{AuthUsersOptions.SectionName}:{nameof(AuthUsersOptions.Key)} must be at least {AuthUsersOptions.MinimumKeyLength} characters.")
            .Validate(options => string.IsNullOrWhiteSpace(options.BaseUrl) || Uri.TryCreate(options.BaseUrl, UriKind.Absolute, out _),
                $"{AuthUsersOptions.SectionName}:{nameof(AuthUsersOptions.BaseUrl)} must be a full address, like http://bateka-auth-api:8080/.")
            .ValidateOnStart();

        services.AddHttpClient<IAuthUsers, AuthUsersClient>((provider, client) =>
        {
            var options = provider.GetRequiredService<IOptions<AuthUsersOptions>>().Value;
            client.Timeout = AuthTimeout;
            if (!options.IsConfigured) return;

            client.BaseAddress = new Uri(options.BaseUrl);
            client.DefaultRequestHeaders.Add(AuthUsersClient.KeyHeader, options.Key);
        });

        services.AddScoped<UserIdMigration>();
        return services;
    }

    /// <summary>
    /// Call it after the database migrations and before taking requests: usernames to ids (once), then the
    /// names into the cache. Reading the names may fail (Bateka.Auth down): they're read on a later request.
    /// Skipped in local development without Bateka.Auth.
    /// </summary>
    public static async Task PrepareGamesUsersAsync(this WebApplication app, CancellationToken ct = default)
    {
        await using var scope = app.Services.CreateAsyncScope();

        if (app.Environment.IsDevelopment() && !scope.ServiceProvider.GetRequiredService<IAuthUsers>().IsConfigured)
            return;

        await scope.ServiceProvider.GetRequiredService<UserIdMigration>().RunAsync(ct);
        await scope.ServiceProvider.GetRequiredService<UserDirectory>().GetNamesAsync([], ct);
    }
}
