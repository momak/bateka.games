using bateka.games.Domain.Entities;
using bateka.games.Engine.Battleship;
using bateka.games.Shared.Matches;

namespace bateka.games.Services.Matches;

/// <summary>
/// A Battleship match replayed from both fleets and the shots. It knows everything, so it never
/// leaves the server: players get <see cref="BattleshipViews"/>.
/// </summary>
public sealed class BattleshipDuel
{
    private readonly BattleshipSea _firstSea;
    private readonly BattleshipSea _secondSea;

    private BattleshipDuel(BattleshipFleet first, BattleshipFleet second)
    {
        _firstSea = new BattleshipSea(first);
        _secondSea = new BattleshipSea(second);
    }

    public MatchSide ToMove { get; private set; } = MatchSide.First;

    /// <summary>Set once one fleet is gone.</summary>
    public MatchSide? Winner { get; private set; }

    /// <summary>The newest shot and who fired it; null before the first.</summary>
    public (MatchSide By, int Cell, ShotOutcome Outcome, ShipKind? Sunk)? LastShot { get; private set; }

    /// <summary>The match so far; null until both fleets are placed.</summary>
    public static BattleshipDuel? For(Match match)
    {
        if (match is not { CreatorFleet: { } creatorCodes, OpponentFleet: { } opponentCodes }) return null;

        var creator = Stored(creatorCodes);
        var opponent = Stored(opponentCodes);
        var duel = match.FirstPlayerId == match.CreatorId
            ? new BattleshipDuel(creator, opponent)
            : new BattleshipDuel(opponent, creator);

        foreach (var cell in match.Moves)
        {
            if (duel.Check(cell) != MatchMoveCheck.Ok)
            {
                throw new InvalidOperationException($"Shot {cell} isn't legal in Battleship match {match.Id}.");
            }

            duel.Fire(cell);
        }

        return duel;
    }

    /// <summary>The fleet of the player in this seat, with the shots at it.</summary>
    public BattleshipSea SeaOf(MatchSide side) => side == MatchSide.First ? _firstSea : _secondSea;

    public MatchMoveCheck Check(int cell)
    {
        if (Winner is not null) return MatchMoveCheck.GameOver;
        if (!BattleshipRules.IsOnBoard(cell)) return MatchMoveCheck.OffTheBoard;
        return SeaOf(Other(ToMove)).CanFire(cell) ? MatchMoveCheck.Ok : MatchMoveCheck.Taken;
    }

    public static MatchSide Other(MatchSide side) => side == MatchSide.First ? MatchSide.Second : MatchSide.First;

    /// <summary>A hit shoots again, like against the computer.</summary>
    private void Fire(int cell)
    {
        var target = SeaOf(Other(ToMove));
        var outcome = target.Fire(cell);
        LastShot = (ToMove, cell, outcome, outcome == ShotOutcome.Sunk ? target.Fleet.ShipAt(cell) : null);

        if (target.AllSunk) Winner = ToMove;
        else if (outcome == ShotOutcome.Miss) ToMove = Other(ToMove);
    }

    /// <summary>Checked when it was placed, so a bad one means the row was changed by hand.</summary>
    private static BattleshipFleet Stored(List<int> codes) =>
        BattleshipFleet.FromCodes(codes) ?? throw new InvalidOperationException("The stored fleet isn't a legal one.");
}
