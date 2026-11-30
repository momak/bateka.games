namespace bateka.games.Engine.DotsAndBoxes;

/// <summary>A group of open boxes joined by empty lines: a chain (open at an end) or a loop.</summary>
public sealed record DotsAndBoxesChain(IReadOnlyList<int> Boxes, bool IsLoop)
{
    public int Length => Boxes.Count;
}

/// <summary>
/// The endgame maths. Once no safe line is left, the open boxes form chains and loops, and every
/// move gives one away. Whoever opens a chain hands the boxes over — but the taker may stop two
/// short (four in a loop) and make the opener open the next one. <see cref="Value"/> works out the
/// best net score (your boxes minus theirs) for the player who must open next.
/// </summary>
public sealed class DotsAndBoxesChains
{
    private readonly Dictionary<string, int> _values = [];

    /// <summary>Chains and loops of boxes nobody owns yet, leaving out <paramref name="skip"/>.</summary>
    public static List<DotsAndBoxesChain> Find(DotsAndBoxesBoard board, IReadOnlySet<int>? skip = null)
    {
        var seen = new bool[board.BoxCount];
        var chains = new List<DotsAndBoxesChain>();

        for (var start = 0; start < board.BoxCount; start++)
        {
            if (seen[start] || board.Owner(start) != DotsPlayer.None || skip?.Contains(start) == true) continue;

            var boxes = new List<int>();
            var queue = new Queue<int>();
            queue.Enqueue(start);
            seen[start] = true;

            while (queue.Count > 0)
            {
                var box = queue.Dequeue();
                boxes.Add(box);

                foreach (var next in Neighbours(board, box))
                {
                    if (next < 0 || seen[next] || skip?.Contains(next) == true) continue;

                    seen[next] = true;
                    queue.Enqueue(next);
                }
            }

            chains.Add(new DotsAndBoxesChain(boxes, IsLoop(board, boxes)));
        }

        return chains;
    }

    /// <summary>For each empty side of an open box: the box across it (-1 for the edge of the board).</summary>
    public static IEnumerable<int> Neighbours(DotsAndBoxesBoard board, int box)
    {
        foreach (var line in board.Sides(box))
        {
            if (board.IsDrawn(line)) continue;

            yield return Across(board, line, box);
        }
    }

    /// <summary>The box on the other side of <paramref name="line"/> from <paramref name="box"/> (-1 for the edge).</summary>
    public static int Across(DotsAndBoxesBoard board, int line, int box)
    {
        var (first, second) = board.Boxes(line);
        return first == box ? second : first;
    }

    /// <summary>
    /// Best net boxes for the player who must open one of <paramref name="chains"/> next. Memoised by
    /// the set of lengths, so the same endgame is worked out once.
    /// </summary>
    public int Value(IReadOnlyList<DotsAndBoxesChain> chains) =>
        Value(chains.Select(chain => (chain.Length, chain.IsLoop)).ToList());

    /// <summary>Net boxes for the player who opens <paramref name="chain"/>, the rest being <paramref name="rest"/>.</summary>
    public int OpenValue(DotsAndBoxesChain chain, IReadOnlyList<DotsAndBoxesChain> rest) =>
        OpenValue(chain.Length, chain.IsLoop, Value(rest));

    private int Value(List<(int Length, bool IsLoop)> chains)
    {
        if (chains.Count == 0) return 0;

        chains.Sort();
        var key = string.Join(',', chains.Select(chain => (chain.IsLoop ? "l" : "c") + chain.Length));
        if (_values.TryGetValue(key, out var cached)) return cached;

        var best = int.MinValue;
        for (var i = 0; i < chains.Count; i++)
        {
            if (i > 0 && chains[i] == chains[i - 1]) continue;

            var rest = new List<(int, bool)>(chains);
            rest.RemoveAt(i);
            best = Math.Max(best, OpenValue(chains[i].Length, chains[i].IsLoop, Value(rest)));
        }

        _values[key] = best;
        return best;
    }

    private static int OpenValue(int length, bool isLoop, int restValue)
    {
        // The taker either takes everything and opens next (length + restValue), or keeps all but
        // 2 (4 in a loop), handing those back so the opener has to open again.
        var takeAll = length + restValue;
        var handBack = isLoop ? length - 8 - restValue : length - 4 - restValue;
        var canHandBack = isLoop || length >= 3; // a 2-chain opened in the middle can't be handed back
        return -(canHandBack ? Math.Max(takeAll, handBack) : takeAll);
    }

    private static bool IsLoop(DotsAndBoxesBoard board, List<int> boxes) =>
        boxes.Count >= 4
        && boxes.All(box => board.SidesDrawn(box) == 2 && Neighbours(board, box).All(next => next >= 0));
}
