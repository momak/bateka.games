using bateka.games.Engine.Battleship;

namespace bateka.games.Presentation;

/// <summary>How Battleship's cells, ships and shots read on screen.</summary>
public static class BattleshipText
{
    /// <summary>"B7": the row as a letter, the column from 1.</summary>
    public static string Cell(int cell) => $"{(char)('A' + BattleshipRules.Row(cell))}{BattleshipRules.Col(cell) + 1}";

    /// <summary>For screen readers: "B7, hit".</summary>
    public static string CellLabel(int cell, SeaCell state) => state switch
    {
        SeaCell.Miss => $"{Cell(cell)}, miss",
        SeaCell.Hit => $"{Cell(cell)}, hit",
        SeaCell.Sunk => $"{Cell(cell)}, sunk",
        _ => Cell(cell)
    };

    public static string Ship(ShipKind ship) => ship.ToString().ToLowerInvariant();

    /// <summary>What the last shot did: "🔥 Hit! Shoot again", "💥 Ana sank your cruiser".</summary>
    /// <param name="opponent">Starts a sentence: "The computer", or the other player's name.</param>
    public static string Shot(BattleshipShot shot, string opponent) => (shot.By, shot.Outcome) switch
    {
        (BattleshipPlayer.You, ShotOutcome.Sunk) => $"💥 You sank their {Ship(shot.Sunk!.Value)}! Shoot again",
        (BattleshipPlayer.You, ShotOutcome.Hit) => "🔥 Hit! Shoot again",
        (BattleshipPlayer.You, _) => "🌊 Miss",
        (_, ShotOutcome.Sunk) => $"💥 {opponent} sank your {Ship(shot.Sunk!.Value)}",
        (_, ShotOutcome.Hit) => $"🔥 {opponent} hit {Cell(shot.Cell)}",
        _ => $"{opponent} missed — your turn"
    };
}
