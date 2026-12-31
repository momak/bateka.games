using bateka.games.Domain.Entities;
using bateka.games.Engine;
using bateka.games.Shared.Contracts.Games;

namespace bateka.games.Services.Boards;

/// <summary>
/// Which board a result counts on: Snake and Mastermind have one, Memory one per size, Tic Tac Toe,
/// Connect Four, Battleship, Minesweeper and Dots and Boxes one per difficulty (every Dots and Boxes size on the same board).
/// </summary>
public sealed record BoardKey(GameKind Game, Difficulty? Difficulty, int? Pairs)
{
    public static BoardKey For(GameResult result) => result.Game switch
    {
        GameKind.Memory => new(result.Game, null, result.Pairs),
        GameKind.TicTacToe or GameKind.ConnectFour or GameKind.DotsAndBoxes or GameKind.Battleship or GameKind.Minesweeper =>
            new(result.Game, result.Difficulty, null),
        _ => new(result.Game, null, null)
    };

    public bool Contains(GameResult result) => For(result) == this;
}
