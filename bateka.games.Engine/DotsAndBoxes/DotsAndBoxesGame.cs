namespace bateka.games.Engine.DotsAndBoxes;

/// <summary>
/// One game against the computer. You (<see cref="DotsPlayer.One"/>) start. The page calls
/// <see cref="Draw"/> for your line, then <see cref="AiMove"/> with a short pause while
/// <see cref="IsAiTurn"/> — the computer keeps the turn after closing a box, so it may draw several.
/// </summary>
public sealed class DotsAndBoxesGame(DotsAndBoxesAi ai)
{
    public DotsAndBoxesBoard Board { get; private set; } = new(DotsAndBoxesRules.DefaultSize);

    public Difficulty Difficulty { get; private set; } = Difficulty.Medium;

    /// <summary>Whose turn it is (stays on the last player once the game is over).</summary>
    public DotsPlayer CurrentPlayer { get; private set; } = DotsPlayer.One;

    public DotsAndBoxesResult Result { get; private set; }

    public bool IsOver => Result != DotsAndBoxesResult.None;

    public bool IsAiTurn => CurrentPlayer == DotsPlayer.Two && !IsOver;

    /// <summary>The line drawn last (-1 before the first move), so the page can highlight it.</summary>
    public int LastLine { get; private set; } = -1;

    public int YourScore => Board.Score(DotsPlayer.One);

    public int ComputerScore => Board.Score(DotsPlayer.Two);

    public void Start(int size, Difficulty difficulty)
    {
        Board = new DotsAndBoxesBoard(size);
        Difficulty = difficulty;
        CurrentPlayer = DotsPlayer.One;
        Result = DotsAndBoxesResult.None;
        LastLine = -1;
    }

    /// <summary>Your line. False when it's the computer's turn, the line is taken, or the game is over.</summary>
    public bool Draw(int line) => !IsOver && !IsAiTurn && Play(line);

    /// <summary>One line by the computer. Returns the line, or -1 when it isn't its turn.</summary>
    public int AiMove()
    {
        if (!IsAiTurn) return -1;

        var line = ai.ChooseLine(Board, DotsPlayer.Two, Difficulty);
        return line >= 0 && Play(line) ? line : -1;
    }

    private bool Play(int line)
    {
        var closed = Board.Draw(line, CurrentPlayer);
        if (closed < 0) return false;

        LastLine = line;

        if (Board.IsFull)
        {
            Result = DotsAndBoxesRules.ResultFor(YourScore, ComputerScore);
            return true;
        }

        if (closed == 0) CurrentPlayer = DotsAndBoxesRules.Other(CurrentPlayer);
        return true;
    }
}
