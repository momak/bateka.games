namespace bateka.games.Engine.Minesweeper;

/// <summary>
/// One game. The mines are laid at the first dig, away from it, so the first tap is always safe and
/// opens an area. The page owns the clock (it runs from the first dig), like Memory Match.
/// </summary>
public sealed class MinesweeperGame(Random random)
{
    private bool[] _mines = [];
    private bool[] _open = [];
    private bool[] _flags = [];

    public Difficulty Difficulty { get; private set; }

    public MinesweeperSetup Setup { get; private set; } = MinesweeperRules.SetupFor(Difficulty.Easy);

    public MinesweeperStatus Status { get; private set; }

    public bool IsOver => Status is MinesweeperStatus.Won or MinesweeperStatus.Lost;

    /// <summary>Mines minus flags; below zero when there are too many flags.</summary>
    public int MinesLeft => Setup.Mines - _flags.Count(flag => flag);

    public void Start(Difficulty difficulty)
    {
        Setup = MinesweeperRules.SetupFor(difficulty);
        Difficulty = difficulty;
        Status = MinesweeperStatus.Ready;
        _mines = new bool[Setup.CellCount];
        _open = new bool[Setup.CellCount];
        _flags = new bool[Setup.CellCount];
    }

    /// <summary>The board as the player may see it, row by row.</summary>
    public IReadOnlyList<MinesweeperCell> Cells() =>
        Enumerable.Range(0, _open.Length).Select(CellAt).ToList();

    /// <summary>
    /// Opens a cell. On an open number with that many flags around it, opens the rest around it — so
    /// a wrong flag can cost the game there. Flagged cells can't be dug. False when nothing happened.
    /// </summary>
    public bool Dig(int cell)
    {
        if (!CanPlay(cell) || _flags[cell]) return false;

        if (Status == MinesweeperStatus.Ready)
        {
            LayMines(cell);
            Status = MinesweeperStatus.Playing;
        }

        var toOpen = _open[cell] ? CellsToClear(cell) : [cell];
        if (toOpen.Count == 0) return false;

        foreach (var target in toOpen) Open(target);

        if (toOpen.Any(target => _mines[target]))
        {
            Status = MinesweeperStatus.Lost;
        }
        else if (_open.Count(open => open) == Setup.SafeCells)
        {
            Status = MinesweeperStatus.Won;
            _flags = [.. _mines]; // the covered cells left are exactly the mines
        }

        return true;
    }

    /// <summary>Puts a flag on a covered cell, or takes it off.</summary>
    public bool ToggleFlag(int cell)
    {
        if (!CanPlay(cell) || _open[cell]) return false;

        _flags[cell] = !_flags[cell];
        return true;
    }

    private bool CanPlay(int cell) => !IsOver && cell >= 0 && cell < _open.Length;

    private int MinesAround(int cell) => MinesweeperRules.Neighbours(Setup, cell).Count(n => _mines[n]);

    /// <summary>Around an open number: what's still covered, once its mines are all flagged; else nothing.</summary>
    private List<int> CellsToClear(int cell)
    {
        var around = MinesweeperRules.Neighbours(Setup, cell).ToList();
        return around.Count(n => _flags[n]) == MinesAround(cell)
            ? around.Where(n => !_open[n] && !_flags[n]).ToList()
            : [];
    }

    /// <summary>Opens a cell and, from one without mines around it, everything next to it — and so on.</summary>
    private void Open(int start)
    {
        var queue = new Queue<int>([start]);
        while (queue.TryDequeue(out var cell))
        {
            if (_open[cell] || _flags[cell]) continue;

            _open[cell] = true;
            if (_mines[cell] || MinesAround(cell) > 0) continue;

            foreach (var neighbour in MinesweeperRules.Neighbours(Setup, cell)) queue.Enqueue(neighbour);
        }
    }

    private void LayMines(int firstCell)
    {
        var free = Enumerable.Range(0, Setup.CellCount)
            .Except([firstCell, .. MinesweeperRules.Neighbours(Setup, firstCell)])
            .ToArray();
        random.Shuffle(free);

        foreach (var cell in free.Take(Setup.Mines)) _mines[cell] = true;
    }

    private MinesweeperCell CellAt(int cell)
    {
        if (_open[cell])
        {
            return _mines[cell]
                ? new(MinesweeperCellState.Exploded, 0)
                : new(MinesweeperCellState.Open, MinesAround(cell));
        }

        var lost = Status == MinesweeperStatus.Lost;
        if (_flags[cell]) return new(lost && !_mines[cell] ? MinesweeperCellState.WrongFlag : MinesweeperCellState.Flagged, 0);

        return new(lost && _mines[cell] ? MinesweeperCellState.Mine : MinesweeperCellState.Covered, 0);
    }
}
