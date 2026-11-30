using bateka.games.Engine.DotsAndBoxes;
using bateka.games.Engine.Mastermind;
using bateka.games.Shared.Contracts.Games;
using bateka.games.Shared.Contracts.Results;

namespace bateka.games.Shared.Validation;

/// <summary>The engine's board, read back from a result request (validator and API both use it).</summary>
public static class ResultRequestBoards
{
    /// <summary>The Mastermind board the request describes, or null while a field is missing.</summary>
    public static MastermindSetup? MastermindBoard(RecordGameResultRequest request) =>
        request is { Columns: { } columns, Colours: { } colours, AllowRepeats: { } repeats, GuessLimit: { } limit }
            ? new MastermindSetup(columns, colours, repeats, limit)
            : null;

    /// <summary>
    /// What a Dots and Boxes score means: more than half the boxes wins, exactly half (4×4 only) is a
    /// draw. Null while the size or score is missing or impossible.
    /// </summary>
    public static GameOutcome? DotsAndBoxesOutcome(RecordGameResultRequest request)
    {
        if (request is not { Columns: { } size, Score: { } mine } || !DotsAndBoxesRules.IsValidSize(size)) return null;

        var boxes = DotsAndBoxesRules.BoxCount(size);
        if (mine < 0 || mine > boxes) return null;

        return DotsAndBoxesRules.ResultFor(mine, boxes - mine) switch
        {
            DotsAndBoxesResult.OneWins => GameOutcome.Win,
            DotsAndBoxesResult.TwoWins => GameOutcome.Loss,
            _ => GameOutcome.Draw
        };
    }
}
