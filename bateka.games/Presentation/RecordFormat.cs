namespace bateka.games.Presentation;

/// <summary>Head-to-head records as text.</summary>
public static class RecordFormat
{
    /// <summary>"5 – 3", "5 – 3 · 1 draw": your wins first.</summary>
    public static string Score(int wins, int losses, int draws) => draws switch
    {
        0 => $"{wins} – {losses}",
        1 => $"{wins} – {losses} · 1 draw",
        _ => $"{wins} – {losses} · {draws} draws"
    };
}
