using Bateka.Users.Extensions;
using bateka.games.Api.Configuration;
using bateka.games.Api.Middleware;

namespace bateka.games.Api.Extensions;

public static class SecurityExtensions
{
    /// <summary>The API key from Bateka.BFF; refuses a key that's set but too short.</summary>
    public static IServiceCollection AddGamesSecurity(this IServiceCollection services)
    {
        services.AddOptions<ApiSecurityOptions>()
            .BindConfiguration(ApiSecurityOptions.SectionName)
            .Validate(options => !options.IsEnabled || options.ApiKey!.Length >= ApiSecurityOptions.MinimumKeyLength,
                $"{ApiSecurityOptions.SectionName}:{nameof(ApiSecurityOptions.ApiKey)} must be at least {ApiSecurityOptions.MinimumKeyLength} characters.")
            .ValidateOnStart();

        return services;
    }

    /// <summary>
    /// API key first (proves the request came through Bateka.BFF), then the user. Call it after the
    /// health / internal endpoints and before MapControllers.
    /// </summary>
    public static IApplicationBuilder UseGamesSecurity(this IApplicationBuilder app) =>
        app.UseMiddleware<ApiKeyMiddleware>()
           .UseBatekaUser();
}
