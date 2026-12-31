namespace bateka.games.Presentation;

public static class TimeFormat
{
    /// <summary>"01:05" for 65 seconds.</summary>
    public static string MinutesSeconds(double seconds)
    {
        var time = TimeSpan.FromSeconds(seconds);
        return $"{(int)time.TotalMinutes:D2}:{time.Seconds:D2}";
    }

    /// <summary>"0:42.3" for 42 390 ms: for times that are compared, so tenths count (cut, not rounded).</summary>
    public static string Tenths(int milliseconds)
    {
        var time = TimeSpan.FromMilliseconds(milliseconds);
        return $"{(int)time.TotalMinutes}:{time.Seconds:D2}.{time.Milliseconds / 100}";
    }
}
