namespace bateka.games.Engine.DotsAndBoxes;

/// <summary>
/// A capture on offer: the line that takes it, the boxes of the chain behind it, and — when exactly
/// two boxes are left ending on an empty line — that far line, where the double-cross is drawn
/// (-1 otherwise).
/// </summary>
public sealed record DotsAndBoxesOffer(int Line, IReadOnlySet<int> Boxes, int HandBackLine)
{
    public static DotsAndBoxesOffer Follow(DotsAndBoxesBoard board, int line)
    {
        var (first, second) = board.Boxes(line);
        var start = first >= 0 && board.SidesDrawn(first) == 3 ? first : second;
        var boxes = new HashSet<int> { start };

        var via = line;
        var current = start;
        while (true)
        {
            var next = DotsAndBoxesChains.Across(board, via, current);
            if (next < 0 || board.Owner(next) != DotsPlayer.None || boxes.Contains(next)) break;
            if (board.SidesDrawn(next) != 2) break; // a junction, or a second box on offer

            boxes.Add(next);
            via = board.Sides(next).First(side => side != via && !board.IsDrawn(side));
            current = next;
        }

        var handBack = -1;
        if (boxes.Count == 2)
        {
            var beyond = DotsAndBoxesChains.Across(board, via, current);
            var beyondOnOffer = beyond >= 0 && board.SidesDrawn(beyond) == 3;
            if (!beyondOnOffer) handBack = via;
        }

        return new DotsAndBoxesOffer(line, boxes, handBack);
    }
}
