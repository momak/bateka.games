namespace bateka.games.Engine.Battleship;

/// <summary>
/// The computer's aim. It only gets what a player would see (<see cref="BattleshipSea.Cells"/> and
/// which ships are still afloat), so no level can peek at your fleet.
/// <list type="bullet">
/// <item><b>Easy</b> — any cell it hasn't tried, and it forgets about hits.</item>
/// <item><b>Medium</b> — random until it hits, then follows the ship until it sinks.</item>
/// <item><b>Hard</b> — counts every way the ships still afloat could lie, and shoots where most of
/// them overlap.</item>
/// </list>
/// </summary>
public sealed class BattleshipAi(Random random)
{
    /// <summary>How much more a layout counts for each open hit it explains.</summary>
    private const long HitWeight = 50;

    /// <summary>The cell to shoot at, or -1 when every cell has been tried.</summary>
    public int ChooseCell(IReadOnlyList<SeaCell> sea, IReadOnlyCollection<ShipKind> afloat, Difficulty difficulty)
    {
        var untried = Enumerable.Range(0, sea.Count).Where(cell => sea[cell] == SeaCell.Unknown).ToList();
        if (untried.Count == 0) return -1;

        return difficulty switch
        {
            Difficulty.Easy => Pick(untried),
            Difficulty.Medium => Follow(sea) ?? Pick(untried),
            _ => MostLikely(sea, afloat) ?? Pick(untried)
        };
    }

    private int Pick(IReadOnlyList<int> cells) => cells[random.Next(cells.Count)];

    /// <summary>Next to an open hit: past the end of a line of hits when there is one, otherwise any side.</summary>
    private int? Follow(IReadOnlyList<SeaCell> sea)
    {
        var beside = new List<int>();
        var inLine = new List<int>();

        for (var hit = 0; hit < sea.Count; hit++)
        {
            if (sea[hit] != SeaCell.Hit) continue;

            foreach (var next in BattleshipRules.Neighbours(hit).Where(cell => sea[cell] == SeaCell.Unknown))
            {
                beside.Add(next);

                // the cell on the other side of the hit is a hit too
                var opposite = hit - (next - hit);
                if (BattleshipRules.Neighbours(hit).Contains(opposite) && sea[opposite] == SeaCell.Hit) inLine.Add(next);
            }
        }

        return inLine.Count > 0 ? Pick(inLine) : beside.Count > 0 ? Pick(beside) : null;
    }

    private int? MostLikely(IReadOnlyList<SeaCell> sea, IReadOnlyCollection<ShipKind> afloat)
    {
        var chasing = sea.Contains(SeaCell.Hit);
        var weights = new long[sea.Count];

        foreach (var ship in afloat)
        {
            foreach (var horizontal in new[] { true, false })
            {
                for (var start = 0; start < sea.Count; start++)
                {
                    if (BattleshipRules.Line(start, BattleshipRules.LengthOf(ship), horizontal) is not { } cells) continue;
                    if (cells.Any(cell => sea[cell] is SeaCell.Miss or SeaCell.Sunk)) continue;

                    var hits = cells.Count(cell => sea[cell] == SeaCell.Hit);
                    if (chasing && hits == 0) continue; // finish the ship it found first

                    var weight = 1L;
                    for (var i = 0; i < hits; i++) weight *= HitWeight;
                    foreach (var cell in cells.Where(cell => sea[cell] == SeaCell.Unknown)) weights[cell] += weight;
                }
            }
        }

        var best = weights.Max();
        return best == 0 ? null : Pick(Enumerable.Range(0, sea.Count).Where(cell => weights[cell] == best).ToList());
    }
}
