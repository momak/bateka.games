namespace bateka.games.Engine.Battleship;

/// <summary>A shot that was fired. <see cref="Sunk"/> is the ship it took down, if any.</summary>
public sealed record BattleshipShot(BattleshipPlayer By, int Cell, ShotOutcome Outcome, ShipKind? Sunk);
