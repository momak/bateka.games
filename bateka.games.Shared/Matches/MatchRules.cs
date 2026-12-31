using bateka.games.Engine.DotsAndBoxes;
using bateka.games.Shared.Contracts.Games;

namespace bateka.games.Shared.Matches;

/// <summary>
/// The referee of online matches. The server replays the stored moves to check a new one, the
/// client replays them to draw the board — same code, so they can't disagree.
/// <see cref="MatchSide.First"/> starts and the turn passes after every move — except in Dots and
/// Boxes, where closing a box means you go again, so whose turn it is always comes from a replay.
/// Dots and Boxes also needs its board size (<paramref name="boardSize"/>, boxes per side).
/// </summary>
public static class MatchRules
{
    public static bool Supports(GameKind game) =>
        game is GameKind.TicTacToe or GameKind.ConnectFour or GameKind.DotsAndBoxes or GameKind.Battleship;

    /// <summary>
    /// Whether the players hide something from each other. Such a match has a placing phase, and only
    /// the server can replay it: the methods below don't work for it (the Services' MatchReferee does).
    /// </summary>
    public static bool HasFleets(GameKind game) => game == GameKind.Battleship;

    /// <summary>Whether the game is played on a board size picked when creating the match.</summary>
    public static bool HasBoardSize(GameKind game) => game == GameKind.DotsAndBoxes;

    /// <summary>A size the game offers — and none for games without sizes.</summary>
    public static bool IsValidBoardSize(GameKind game, int? boardSize) =>
        HasBoardSize(game) ? boardSize is { } size && DotsAndBoxesRules.IsValidSize(size) : boardSize is null;

    /// <summary>Whose turn it is after <paramref name="moves"/>.</summary>
    public static MatchSide SideToMove(GameKind game, IReadOnlyList<int> moves, int? boardSize = null) =>
        Replay(game, moves, boardSize).ToMove;

    /// <summary>The board after <paramref name="moves"/>. Throws if they aren't a legal game (stored moves always are).</summary>
    public static MatchPosition Replay(GameKind game, IReadOnlyList<int> moves, int? boardSize = null)
    {
        var board = BoardFor(game, boardSize);
        var side = MatchSide.First;
        for (var i = 0; i < moves.Count; i++)
        {
            if (board.Check(moves[i]) != MatchMoveCheck.Ok)
            {
                throw new InvalidOperationException($"Move {i + 1} ({moves[i]}) isn't legal in this {game} match.");
            }

            side = Next(board, moves[i], side);
        }

        var winner = board.Winner();
        return new MatchPosition(
            board.Cells(),
            side,
            winner,
            IsDraw: winner is null && board.IsFull,
            board.WinningCells());
    }

    /// <summary>Whether <paramref name="move"/> can be played next.</summary>
    public static MatchMoveCheck Check(GameKind game, IReadOnlyList<int> moves, int move, int? boardSize = null)
    {
        var board = BoardFor(game, boardSize);
        var side = MatchSide.First;
        foreach (var played in moves)
        {
            side = Next(board, played, side);
        }

        return board.Check(move);
    }

    /// <summary>Plays the move and returns who moves next.</summary>
    private static MatchSide Next(IMatchBoard board, int move, MatchSide side) =>
        board.Play(move, side) ? side : Other(side);

    private static MatchSide Other(MatchSide side) => side == MatchSide.First ? MatchSide.Second : MatchSide.First;

    private static IMatchBoard BoardFor(GameKind game, int? boardSize) => game switch
    {
        GameKind.TicTacToe => new TicTacToeMatchBoard(),
        GameKind.ConnectFour => new ConnectFourMatchBoard(),
        GameKind.DotsAndBoxes when boardSize is { } size && DotsAndBoxesRules.IsValidSize(size) => new DotsAndBoxesMatchBoard(size),
        GameKind.DotsAndBoxes => throw new ArgumentOutOfRangeException(nameof(boardSize), boardSize, "Dots and Boxes needs a board size of 3, 4 or 5."),
        GameKind.Battleship => throw new ArgumentOutOfRangeException(nameof(game), game, "Needs both fleets, which only the server has."),
        _ => throw new ArgumentOutOfRangeException(nameof(game), game, "Not playable online.")
    };
}
