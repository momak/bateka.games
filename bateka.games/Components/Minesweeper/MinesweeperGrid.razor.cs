using bateka.games.Engine.Minesweeper;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace bateka.games.Components.Minesweeper;

/// <summary>
/// Draws the field and tells a tap from a long press. The press is timed here because iPhones send
/// no contextmenu event for it; Android does, so that one is ignored for a finger.
/// </summary>
public partial class MinesweeperGrid : IDisposable
{
    private const int LongPressMs = 400;
    private const string TouchPointer = "touch";
    private const string Flag = "🚩";
    private const string Mine = "💣";
    private const string WrongFlag = "❌";

    [Parameter, EditorRequired] public MinesweeperSetup Setup { get; set; } = default!;

    [Parameter, EditorRequired] public IReadOnlyList<MinesweeperCell> Cells { get; set; } = [];

    [Parameter] public bool Enabled { get; set; }

    [Parameter] public EventCallback<int> OnTap { get; set; }

    [Parameter] public EventCallback<int> OnFlag { get; set; }

    private CancellationTokenSource? _press;

    /// <summary>The last pointer was a finger.</summary>
    private bool _touching;

    /// <summary>This press already set a flag, so the click that follows it isn't a tap.</summary>
    private bool _longPressed;

    /// <summary>The css needs both numbers: the cells are as big as the width and the height allow.</summary>
    private string FieldStyle => $"--rows: {Setup.Rows}; --columns: {Setup.Columns}";

    private async Task PressAsync(int cell, PointerEventArgs e)
    {
        Release();
        _longPressed = false;
        _touching = e.PointerType == TouchPointer;
        if (!_touching || !Enabled) return;

        var press = _press = new CancellationTokenSource();
        try
        {
            await Task.Delay(LongPressMs, press.Token);
        }
        catch (OperationCanceledException)
        {
            return; // lifted, or it became a scroll
        }

        _longPressed = true;
        await OnFlag.InvokeAsync(cell);
    }

    private void Release()
    {
        _press?.Cancel();
        _press?.Dispose();
        _press = null;
    }

    private async Task TapAsync(int cell)
    {
        if (_longPressed)
        {
            _longPressed = false;
            return;
        }

        if (Enabled) await OnTap.InvokeAsync(cell);
    }

    private async Task RightClickAsync(int cell)
    {
        if (Enabled && !_touching) await OnFlag.InvokeAsync(cell);
    }

    private static string CellText(MinesweeperCell cell) => cell.State switch
    {
        MinesweeperCellState.Flagged => Flag,
        MinesweeperCellState.Mine or MinesweeperCellState.Exploded => Mine,
        MinesweeperCellState.WrongFlag => WrongFlag,
        MinesweeperCellState.Open when cell.MinesAround > 0 => cell.MinesAround.ToString(),
        _ => string.Empty
    };

    private static string CellClass(MinesweeperCell cell) => cell.State switch
    {
        MinesweeperCellState.Open => $"cell cell--open cell--n{cell.MinesAround}",
        MinesweeperCellState.Exploded => "cell cell--exploded",
        MinesweeperCellState.Mine => "cell cell--open",
        _ => "cell"
    };

    /// <summary>For screen readers: "row 3, column 5, flagged".</summary>
    private string CellLabel(int cell)
    {
        var state = Cells[cell] switch
        {
            { State: MinesweeperCellState.Open, MinesAround: 0 } => "empty",
            { State: MinesweeperCellState.Open } open => open.MinesAround.ToString(),
            { State: MinesweeperCellState.Flagged } => "flagged",
            { State: MinesweeperCellState.WrongFlag } => "wrong flag",
            { State: MinesweeperCellState.Covered } => "covered",
            _ => "mine"
        };
        return $"row {cell / Setup.Columns + 1}, column {cell % Setup.Columns + 1}, {state}";
    }

    public void Dispose()
    {
        Release();
        GC.SuppressFinalize(this);
    }
}
