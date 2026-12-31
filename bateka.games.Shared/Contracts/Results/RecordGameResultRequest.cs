using bateka.games.Engine;
using bateka.games.Shared.Contracts.Games;

namespace bateka.games.Shared.Contracts.Results;

/// <summary>
/// One finished game. Which fields are needed depends on <see cref="Game"/> — the validator checks
/// that only the right ones are set:
/// Snake: Score, Length. Memory: Pairs, Moves, DurationMs. Tic Tac Toe and Connect Four (against
/// the computer only): Difficulty, Moves. Mastermind: Columns, Colours, AllowRepeats, GuessLimit,
/// Moves (guesses used), DurationMs — its points are worked out by the API, never sent.
/// Dots and Boxes (against the computer only): Difficulty, Columns (boxes per side), Score (your boxes).
/// Battleship (against the computer only): Difficulty, Moves (your shots).
/// Minesweeper: Difficulty (the board), DurationMs.
/// </summary>
public sealed class RecordGameResultRequest
{
    public GameKind Game { get; init; }
    public GameOutcome Outcome { get; init; }

    /// <summary>Tic Tac Toe, Connect Four, Dots and Boxes, Battleship and Minesweeper.</summary>
    public Difficulty? Difficulty { get; init; }

    /// <summary>Memory: the board size.</summary>
    public int? Pairs { get; init; }

    /// <summary>Snake: points. Dots and Boxes: the boxes you won (the computer has the rest).</summary>
    public int? Score { get; init; }

    /// <summary>Snake: cells long at the end.</summary>
    public int? Length { get; init; }

    /// <summary>
    /// Memory: pairs turned over. Tic Tac Toe: moves by both sides. Connect Four: your own discs.
    /// Mastermind: guesses used. Battleship: shots you fired.
    /// </summary>
    public int? Moves { get; init; }

    /// <summary>Memory, Mastermind and Minesweeper: how long it took.</summary>
    public int? DurationMs { get; init; }

    /// <summary>Mastermind: the board — code length. Dots and Boxes: boxes per side (3, 4 or 5).</summary>
    public int? Columns { get; init; }

    /// <summary>Mastermind: the board — colours to choose from.</summary>
    public int? Colours { get; init; }

    /// <summary>Mastermind: the board — may a colour repeat in the code.</summary>
    public bool? AllowRepeats { get; init; }

    /// <summary>Mastermind: guesses the player allowed themselves (a loss used them all).</summary>
    public int? GuessLimit { get; init; }
}
