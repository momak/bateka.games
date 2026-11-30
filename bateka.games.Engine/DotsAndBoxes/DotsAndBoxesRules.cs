namespace bateka.games.Engine.DotsAndBoxes;

/// <summary>
/// Board sizes, counted in boxes per side: 3×3 (quick), 4×4, 5×5 (classic). Odd sizes have an odd
/// number of boxes, so only 4×4 can end in a draw.
/// </summary>
public static class DotsAndBoxesRules
{
    public const int MinSize = 3;
    public const int MaxSize = 5;
    public const int DefaultSize = 4;

    public static IReadOnlyList<int> Sizes { get; } = [3, 4, 5];

    public static bool IsValidSize(int size) => size is >= MinSize and <= MaxSize;

    public static int BoxCount(int size) => size * size;

    /// <summary>Horizontal lines (size + 1 rows of size) plus vertical lines (size rows of size + 1).</summary>
    public static int LineCount(int size) => 2 * size * (size + 1);

    public static DotsPlayer Other(DotsPlayer player) => player == DotsPlayer.One ? DotsPlayer.Two : DotsPlayer.One;

    public static DotsAndBoxesResult ResultFor(int scoreOne, int scoreTwo) =>
        scoreOne > scoreTwo ? DotsAndBoxesResult.OneWins
        : scoreTwo > scoreOne ? DotsAndBoxesResult.TwoWins
        : DotsAndBoxesResult.Draw;
}
