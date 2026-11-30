using bateka.games.Engine.DotsAndBoxes;
using Microsoft.AspNetCore.Components;

namespace bateka.games.Components.DotsAndBoxes;

/// <summary>
/// Draws a <see cref="DotsAndBoxesBoard"/> and reports which empty line was tapped. It doesn't play:
/// the page decides whether the tap is a move. Player One is blue, Two red.
/// </summary>
public partial class DotsAndBoxesGrid
{
    /// <summary>SVG units per box; the SVG scales to the width it gets.</summary>
    private const int Cell = 100;
    private const int Margin = 20;

    /// <summary>How far the touch area stops short of each dot, so two neighbouring lines don't overlap there.</summary>
    private const int HitInset = 16;

    [Parameter, EditorRequired] public DotsAndBoxesBoard Board { get; set; } = default!;

    /// <summary>Taps count only while this is true (your turn).</summary>
    [Parameter] public bool Enabled { get; set; }

    /// <summary>Highlighted as the last move (-1 for none).</summary>
    [Parameter] public int LastLine { get; set; } = -1;

    /// <summary>Box letters: "Y" / "C" against the computer, initials online.</summary>
    [Parameter] public string OneInitial { get; set; } = "Y";

    [Parameter] public string TwoInitial { get; set; } = "C";

    [Parameter] public EventCallback<int> OnLine { get; set; }

    private int Extent => 2 * Margin + Board.Size * Cell;

    private Task OnSlotClickAsync(int line) => Enabled ? OnLine.InvokeAsync(line) : Task.CompletedTask;

    private (int X, int Y) BoxCorner(int box) => (Margin + box % Board.Size * Cell, Margin + box / Board.Size * Cell);

    private (int X1, int Y1, int X2, int Y2) Ends(int line)
    {
        var (horizontal, row, col) = Board.Locate(line);
        var x = Margin + col * Cell;
        var y = Margin + row * Cell;
        return horizontal ? (x, y, x + Cell, y) : (x, y, x, y + Cell);
    }

    /// <summary>Moves <paramref name="from"/> a little towards <paramref name="to"/> (same value when they're equal).</summary>
    private static int Inset(int from, int to) => from + Math.Sign(to - from) * HitInset;

    private string DrawnClass(int line)
    {
        var classes = $"dab-line dab-line--{SideClass(Board.DrawnBy(line))}";
        return line == LastLine ? $"{classes} dab-line--last" : classes;
    }

    private static string SideClass(DotsPlayer player) => player == DotsPlayer.One ? "one" : "two";

    private string Initial(DotsPlayer owner) => owner == DotsPlayer.One ? OneInitial : TwoInitial;
}
