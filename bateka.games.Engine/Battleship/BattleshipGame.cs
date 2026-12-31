namespace bateka.games.Engine.Battleship;

/// <summary>
/// One game against the computer. You shoot first. The page calls <see cref="Fire"/> for your shot,
/// then <see cref="AiFire"/> with a pause while <see cref="IsAiTurn"/> — whoever hits shoots again.
/// </summary>
public sealed class BattleshipGame(BattleshipAi ai, Random random)
{
    /// <summary>Your fleet, and the computer's shots at it.</summary>
    public BattleshipSea YourSea { get; private set; } = new(BattleshipFleet.CreateRandom(random));

    /// <summary>The computer's fleet, and your shots at it.</summary>
    public BattleshipSea EnemySea { get; private set; } = new(BattleshipFleet.CreateRandom(random));

    public Difficulty Difficulty { get; private set; } = Difficulty.Medium;

    public BattleshipPlayer CurrentPlayer { get; private set; } = BattleshipPlayer.You;

    /// <summary>Null until one fleet is gone.</summary>
    public BattleshipPlayer? Winner { get; private set; }

    public BattleshipShot? LastShot { get; private set; }

    public bool IsOver => Winner is not null;

    public bool IsAiTurn => !IsOver && CurrentPlayer == BattleshipPlayer.Opponent;

    public int YourShots => EnemySea.ShotsFired;

    /// <summary>Starts with a copy of your fleet, so changing the original later doesn't move ships mid-game.</summary>
    public void Start(BattleshipFleet yourFleet, Difficulty difficulty)
    {
        YourSea = new BattleshipSea(yourFleet);
        EnemySea = new BattleshipSea(BattleshipFleet.CreateRandom(random));
        Difficulty = difficulty;
        CurrentPlayer = BattleshipPlayer.You;
        Winner = null;
        LastShot = null;
    }

    /// <summary>Your shot. False when it isn't your turn, the cell was tried before, or the game is over.</summary>
    public bool Fire(int cell) => !IsOver && !IsAiTurn && Shoot(EnemySea, cell);

    /// <summary>One shot by the computer. False when it isn't its turn.</summary>
    public bool AiFire() =>
        IsAiTurn && Shoot(YourSea, ai.ChooseCell(YourSea.Cells(), YourSea.Afloat, Difficulty));

    private bool Shoot(BattleshipSea sea, int cell)
    {
        var outcome = sea.Fire(cell);
        if (outcome == ShotOutcome.NotAllowed) return false;

        LastShot = new BattleshipShot(CurrentPlayer, cell, outcome,
            outcome == ShotOutcome.Sunk ? sea.Fleet.ShipAt(cell) : null);

        if (sea.AllSunk)
        {
            Winner = CurrentPlayer;
        }
        else if (outcome == ShotOutcome.Miss)
        {
            CurrentPlayer = CurrentPlayer == BattleshipPlayer.You ? BattleshipPlayer.Opponent : BattleshipPlayer.You;
        }

        return true;
    }
}
