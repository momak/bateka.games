namespace bateka.games.Engine.DotsAndBoxes;

/// <summary>
/// Looks ahead on the real board for Hard, once the game is small enough. Both sides are assumed to
/// play sensibly: no box is given away while a safe line exists, boxes on offer are taken, and the
/// only choice while taking is whether to hand back the last two of a chain (the double-cross).
/// Results are remembered by the set of drawn lines (one bit each, at most 60), so a position is
/// worked out once. Gives up (returns null) after <see cref="NodeBudget"/> positions, so a move
/// never takes long — Hard then falls back to the chain maths.
/// </summary>
public sealed class DotsAndBoxesSolver
{
    public const int NodeBudget = 10_000;

    private readonly Dictionary<ulong, int> _values = [];
    private int _nodes;

    /// <summary>The best line for the player to move, or null when the search is too big.</summary>
    public int? BestLine(DotsAndBoxesBoard board)
    {
        _nodes = 0;
        try
        {
            var bestValue = int.MinValue;
            var bestLine = -1;
            foreach (var (line, _) in Choices(board))
            {
                var value = ValueAfter(board, line);
                if (value > bestValue)
                {
                    bestValue = value;
                    bestLine = line;
                }
            }

            return bestLine >= 0 ? bestLine : null;
        }
        catch (BudgetExceeded)
        {
            return null;
        }
    }

    /// <summary>Net boxes (mine minus theirs, from here on) for the player to move.</summary>
    private int Value(DotsAndBoxesBoard board)
    {
        if (board.IsFull) return 0;

        var key = Key(board);
        if (_values.TryGetValue(key, out var cached)) return cached;

        if (++_nodes > NodeBudget) throw new BudgetExceeded();

        var best = int.MinValue;
        foreach (var (line, _) in Choices(board))
        {
            best = Math.Max(best, ValueAfter(board, line));
        }

        _values[key] = best;
        return best;
    }

    private int ValueAfter(DotsAndBoxesBoard board, int line)
    {
        var next = board.Clone();
        var closed = next.Draw(line, DotsPlayer.None);
        return closed > 0 ? closed + Value(next) : -Value(next);
    }

    /// <summary>
    /// The lines worth trying: a plain box on offer is simply taken; a two-box ending may be taken or
    /// handed back; otherwise every safe line, or — when none is left — every line.
    /// </summary>
    private static IEnumerable<(int Line, bool Capture)> Choices(DotsAndBoxesBoard board)
    {
        var empty = board.EmptyLines().ToList();
        var captures = empty.Where(line => board.WouldClose(line) > 0).ToList();

        if (captures.Count > 0)
        {
            var offers = captures.Select(line => DotsAndBoxesOffer.Follow(board, line)).ToList();
            var plain = offers.FirstOrDefault(offer => offer.HandBackLine < 0) ?? (offers.Count > 1 ? offers[0] : null);
            if (plain is not null)
            {
                yield return (plain.Line, true);
                yield break;
            }

            yield return (offers[0].Line, true);
            yield return (offers[0].HandBackLine, false);
            yield break;
        }

        var safe = empty.Where(board.IsSafe).ToList();
        foreach (var line in safe.Count > 0 ? safe : empty)
        {
            yield return (line, false);
        }
    }

    private static ulong Key(DotsAndBoxesBoard board)
    {
        ulong key = 0;
        for (var line = 0; line < board.LineCount; line++)
        {
            if (board.IsDrawn(line)) key |= 1UL << line;
        }

        return key;
    }

    private sealed class BudgetExceeded : Exception;
}
