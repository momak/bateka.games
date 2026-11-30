using bateka.games.Engine.DotsAndBoxes;

namespace bateka.games.Shared.Matches;

/// <summary>
/// Dots and Boxes for two people: First is <see cref="DotsPlayer.One"/> (blue), Second
/// <see cref="DotsPlayer.Two"/> (red). Moves are line numbers (see <see cref="DotsAndBoxesBoard"/>).
/// Closing a box keeps the turn. <see cref="Cells"/> are the boxes' owners, row by row.
/// </summary>
internal sealed class DotsAndBoxesMatchBoard(int size) : IMatchBoard
{
    private readonly DotsAndBoxesBoard _board = new(size);

    public bool IsFull => _board.IsFull;

    public MatchMoveCheck Check(int move)
    {
        if (IsFull) return MatchMoveCheck.GameOver;
        if (!_board.IsValidLine(move)) return MatchMoveCheck.OffTheBoard;
        return _board.IsDrawn(move) ? MatchMoveCheck.Taken : MatchMoveCheck.Ok;
    }

    public bool Play(int move, MatchSide side) => _board.Draw(move, ToPlayer(side)) > 0;

    /// <summary>Only once every line is drawn: whoever has more boxes (null for a draw, or while playing).</summary>
    public MatchSide? Winner()
    {
        if (!IsFull) return null;

        return DotsAndBoxesRules.ResultFor(_board.Score(DotsPlayer.One), _board.Score(DotsPlayer.Two)) switch
        {
            DotsAndBoxesResult.OneWins => MatchSide.First,
            DotsAndBoxesResult.TwoWins => MatchSide.Second,
            _ => null
        };
    }

    public IReadOnlyList<MatchSide?> Cells() =>
        Enumerable.Range(0, _board.BoxCount).Select(box => ToSide(_board.Owner(box))).ToList();

    public IReadOnlyList<int> WinningCells() => [];

    private static DotsPlayer ToPlayer(MatchSide side) => side == MatchSide.First ? DotsPlayer.One : DotsPlayer.Two;

    private static MatchSide? ToSide(DotsPlayer player) => player switch
    {
        DotsPlayer.One => MatchSide.First,
        DotsPlayer.Two => MatchSide.Second,
        _ => null
    };
}
