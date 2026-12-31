namespace bateka.games.Api.Hubs;

/// <summary>One SignalR group per match: every connection with its page open, player or not — so nothing secret goes here.</summary>
public static class MatchGroups
{
    public static string For(Guid matchId) => $"match:{matchId}";
}
