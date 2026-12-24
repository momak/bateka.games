namespace bateka.games.Services.UserIds;

/// <summary>A user as stored now, and what it becomes. <c>IsMoved</c> is false when it's set aside instead ("former:…").</summary>
public sealed record UserIdChange(string From, string To, bool IsMoved);
