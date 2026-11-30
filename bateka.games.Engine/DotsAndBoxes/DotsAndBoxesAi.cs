namespace bateka.games.Engine.DotsAndBoxes;

/// <summary>
/// The computer.
/// <list type="bullet">
/// <item><b>Easy</b> — takes a box it's offered about half the time, otherwise any line.</item>
/// <item><b>Medium</b> — always takes boxes, never gives one away while a safe line is left, then
/// opens the smallest chain.</item>
/// <item><b>Hard</b> — like Medium, but near the end it looks ahead to be the one who doesn't have to
/// open the first long chain, picks which chain to open by the endgame maths, and stops two boxes
/// short of a chain (the double-cross) when that wins more.</item>
/// </list>
/// </summary>
public sealed class DotsAndBoxesAi(Random random)
{
    /// <summary>Hard starts looking ahead to the end (<see cref="DotsAndBoxesSolver"/>) once this few safe lines are left.</summary>
    public const int LookAheadSafeLines = 12;

    private readonly DotsAndBoxesChains _chains = new();

    // Kept between moves (positions it already worked out stay known), new for another board size.
    private DotsAndBoxesSolver? _solver;
    private int _solverSize;

    /// <summary>The line <paramref name="me"/> draws, or -1 when the board is full.</summary>
    public int ChooseLine(DotsAndBoxesBoard board, DotsPlayer me, Difficulty difficulty)
    {
        var empty = board.EmptyLines().ToList();
        if (empty.Count == 0) return -1;

        var captures = empty.Where(line => board.WouldClose(line) > 0).ToList();
        var safe = empty.Where(board.IsSafe).ToList();

        return difficulty switch
        {
            Difficulty.Easy => captures.Count > 0 && random.Next(2) == 0 ? Pick(captures) : Pick(empty),
            Difficulty.Medium => captures.Count > 0 ? Pick(captures)
                : safe.Count > 0 ? Pick(safe)
                : OpenLine(board, smallest: true),
            _ => HardLine(board, captures, safe)
        };
    }

    private DotsAndBoxesSolver Solver(DotsAndBoxesBoard board)
    {
        if (_solver is null || _solverSize != board.Size)
        {
            _solver = new DotsAndBoxesSolver();
            _solverSize = board.Size;
        }

        return _solver;
    }

    private int Pick(List<int> lines) => lines[random.Next(lines.Count)];

    private int HardLine(DotsAndBoxesBoard board, List<int> captures, List<int> safe)
    {
        // Small enough to see to the end? Then play the line that wins most.
        if (safe.Count <= LookAheadSafeLines && Solver(board).BestLine(board) is { } exact) return exact;

        if (captures.Count > 0)
        {
            // While safe lines remain, a box is simply free. After that, think about handing back two.
            return safe.Count > 0 ? captures[0] : EndgameCapture(board, captures);
        }

        return safe.Count == 0 ? OpenLine(board, smallest: false) : Pick(safe);
    }

    // ---- endgame: opening and taking chains ----

    /// <summary>
    /// Takes the boxes on offer. When exactly two are left at the end of a chain, it may instead
    /// draw the far line: no box for now, but the opponent must take those two and open the next chain.
    /// </summary>
    private int EndgameCapture(DotsAndBoxesBoard board, List<int> captures)
    {
        var offers = captures.Select(line => DotsAndBoxesOffer.Follow(board, line)).ToList();

        // Anything that isn't a clean two-box ending is just taken first.
        var plain = offers.FirstOrDefault(offer => offer.HandBackLine < 0);
        if (plain is not null || offers.Count > 1) return (plain ?? offers[0]).Line;

        var only = offers[0];
        var restValue = _chains.Value(DotsAndBoxesChains.Find(board, only.Boxes));
        var takeAll = 2 + restValue;   // take both, then open the next chain
        var handBack = -2 - restValue; // give both, they open the next chain
        return handBack > takeAll ? only.HandBackLine : only.Line;
    }

    /// <summary>No safe line left: open a chain, the one that costs least (Hard) or simply the smallest (Medium).</summary>
    private int OpenLine(DotsAndBoxesBoard board, bool smallest)
    {
        var chains = DotsAndBoxesChains.Find(board);
        if (chains.Count == 0) return Pick(board.EmptyLines().ToList());

        DotsAndBoxesChain chosen;
        if (smallest)
        {
            chosen = chains.MinBy(chain => chain.Length)!;
        }
        else
        {
            chosen = chains
                .Select(chain => (Chain: chain, Value: _chains.OpenValue(chain, chains.Where(other => other != chain).ToList())))
                .OrderByDescending(option => option.Value)
                .ThenBy(option => option.Chain.Length)
                .First().Chain;
        }

        return LineToOpen(board, chosen);
    }

    /// <summary>
    /// Which line of a chain to draw: the middle of a 2-chain (so it can't be handed back),
    /// otherwise an outside line of an end box.
    /// </summary>
    private static int LineToOpen(DotsAndBoxesBoard board, DotsAndBoxesChain chain)
    {
        var inChain = chain.Boxes.ToHashSet();
        var empty = chain.Boxes
            .SelectMany(box => board.Sides(box).Where(side => !board.IsDrawn(side)).Select(side => (Box: box, Line: side)))
            .ToList();

        if (chain is { Length: 2, IsLoop: false })
        {
            var middle = empty.FindIndex(item => inChain.Contains(DotsAndBoxesChains.Across(board, item.Line, item.Box)));
            if (middle >= 0) return empty[middle].Line;
        }

        var outside = empty.FindIndex(item => !inChain.Contains(DotsAndBoxesChains.Across(board, item.Line, item.Box)));
        return empty[outside >= 0 ? outside : 0].Line;
    }
}
