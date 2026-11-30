namespace bateka.games.Engine.DotsAndBoxes;

/// <summary>
/// A square board of <see cref="Size"/>×<see cref="Size"/> boxes. Every line has a plain number, so
/// a move is just an <c>int</c> (it fits <c>Match.Moves</c> as-is):
/// <list type="bullet">
/// <item>horizontal lines first, row by row: <c>row · Size + col</c> (row 0..Size, col 0..Size-1);</item>
/// <item>then vertical lines: <c>H + row · (Size + 1) + col</c> (row 0..Size-1, col 0..Size), H = (Size + 1) · Size.</item>
/// </list>
/// Box <c>row · Size + col</c> has top/bottom horizontals and left/right verticals.
/// </summary>
public sealed class DotsAndBoxesBoard
{
    private readonly bool[] _lines;
    private readonly DotsPlayer[] _lineBy;
    private readonly DotsPlayer[] _owners;
    private readonly int[] _sides;

    public DotsAndBoxesBoard(int size)
    {
        if (!DotsAndBoxesRules.IsValidSize(size))
        {
            throw new ArgumentOutOfRangeException(nameof(size), size, "Board size must be 3, 4 or 5.");
        }

        Size = size;
        _lines = new bool[DotsAndBoxesRules.LineCount(size)];
        _lineBy = new DotsPlayer[_lines.Length];
        _owners = new DotsPlayer[DotsAndBoxesRules.BoxCount(size)];
        _sides = new int[_owners.Length];
    }

    private DotsAndBoxesBoard(DotsAndBoxesBoard other)
    {
        Size = other.Size;
        _lines = (bool[])other._lines.Clone();
        _lineBy = (DotsPlayer[])other._lineBy.Clone();
        _owners = (DotsPlayer[])other._owners.Clone();
        _sides = (int[])other._sides.Clone();
        DrawnCount = other.DrawnCount;
    }

    public int Size { get; }

    public int LineCount => _lines.Length;

    public int BoxCount => _owners.Length;

    public int DrawnCount { get; private set; }

    public bool IsFull => DrawnCount == LineCount;

    private int HorizontalCount => (Size + 1) * Size;

    public static int Horizontal(int size, int row, int col) => row * size + col;

    public static int Vertical(int size, int row, int col) => (size + 1) * size + row * (size + 1) + col;

    public bool IsHorizontal(int line) => line < HorizontalCount;

    /// <summary>Where a line sits: its row and column in the horizontal or vertical grid.</summary>
    public (bool Horizontal, int Row, int Col) Locate(int line) =>
        IsHorizontal(line)
            ? (true, line / Size, line % Size)
            : (false, (line - HorizontalCount) / (Size + 1), (line - HorizontalCount) % (Size + 1));

    public bool IsValidLine(int line) => line >= 0 && line < LineCount;

    public bool IsDrawn(int line) => _lines[line];

    /// <summary>Who drew the line (None while it's empty).</summary>
    public DotsPlayer DrawnBy(int line) => _lineBy[line];

    public DotsPlayer Owner(int box) => _owners[box];

    public int SidesDrawn(int box) => _sides[box];

    public int Score(DotsPlayer player) => _owners.Count(owner => owner == player);

    /// <summary>The four sides of a box: top, bottom, left, right.</summary>
    public int[] Sides(int box)
    {
        var row = box / Size;
        var col = box % Size;
        return
        [
            Horizontal(Size, row, col),
            Horizontal(Size, row + 1, col),
            Vertical(Size, row, col),
            Vertical(Size, row, col + 1)
        ];
    }

    /// <summary>The one or two boxes next to a line (the second is -1 on the edge).</summary>
    public (int First, int Second) Boxes(int line)
    {
        var (horizontal, row, col) = Locate(line);
        if (horizontal)
        {
            var above = row > 0 ? (row - 1) * Size + col : -1;
            var below = row < Size ? row * Size + col : -1;
            return above >= 0 ? (above, below) : (below, -1);
        }

        var left = col > 0 ? row * Size + col - 1 : -1;
        var right = col < Size ? row * Size + col : -1;
        return left >= 0 ? (left, right) : (right, -1);
    }

    public IEnumerable<int> EmptyLines()
    {
        for (var line = 0; line < _lines.Length; line++)
        {
            if (!_lines[line]) yield return line;
        }
    }

    /// <summary>
    /// Draws a line for <paramref name="player"/>. Returns how many boxes it closed (0, 1 or 2),
    /// or -1 when the line doesn't exist or is already drawn.
    /// </summary>
    public int Draw(int line, DotsPlayer player)
    {
        if (!IsValidLine(line) || _lines[line]) return -1;

        _lines[line] = true;
        _lineBy[line] = player;
        DrawnCount++;

        var closed = 0;
        var (first, second) = Boxes(line);
        foreach (var box in new[] { first, second })
        {
            if (box < 0) continue;

            _sides[box]++;
            if (_sides[box] == 4)
            {
                _owners[box] = player;
                closed++;
            }
        }

        return closed;
    }

    /// <summary>How many boxes this line would close right now.</summary>
    public int WouldClose(int line)
    {
        var (first, second) = Boxes(line);
        return (first >= 0 && _sides[first] == 3 ? 1 : 0) + (second >= 0 && _sides[second] == 3 ? 1 : 0);
    }

    /// <summary>A line that neither closes a box nor gives one away (no box next to it ends up with 3 sides).</summary>
    public bool IsSafe(int line)
    {
        if (_lines[line]) return false;

        var (first, second) = Boxes(line);
        return (first < 0 || _sides[first] < 2) && (second < 0 || _sides[second] < 2);
    }

    public DotsAndBoxesBoard Clone() => new(this);

    /// <summary>
    /// Plays <paramref name="moves"/> from an empty board, <paramref name="first"/> starting. Closing a
    /// box keeps the turn, so whose turn it is can't be worked out from the move count. Null when a
    /// move is not allowed (off the board or drawn twice).
    /// </summary>
    public static DotsAndBoxesReplay? Replay(int size, IEnumerable<int> moves, DotsPlayer first = DotsPlayer.One)
    {
        if (!DotsAndBoxesRules.IsValidSize(size)) return null;

        var board = new DotsAndBoxesBoard(size);
        var toMove = first;
        foreach (var line in moves)
        {
            if (board.IsFull) return null;

            var closed = board.Draw(line, toMove);
            if (closed < 0) return null;
            if (closed == 0) toMove = DotsAndBoxesRules.Other(toMove);
        }

        return new DotsAndBoxesReplay(board, toMove);
    }
}

/// <summary>A board rebuilt from its moves, and who draws next (meaningless once it's full).</summary>
public sealed record DotsAndBoxesReplay(DotsAndBoxesBoard Board, DotsPlayer ToMove);
