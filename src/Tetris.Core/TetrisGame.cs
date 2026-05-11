namespace Tetris.Core;

public enum Cell
{
    Empty,
    Cyan,
    Blue,
    Orange,
    Yellow,
    Green,
    Purple,
    Red
}

public sealed class TetrisGame
{
    public const int Columns = 10;
    public const int Rows = 20;
    public const int PreviewSize = 4;

    private static readonly Cell[][] Pieces =
    [
        [Cell.Cyan, Cell.Cyan, Cell.Cyan, Cell.Cyan],
        [Cell.Blue, Cell.Blue, Cell.Blue, Cell.Blue],
        [Cell.Orange, Cell.Orange, Cell.Orange, Cell.Orange],
        [Cell.Yellow, Cell.Yellow, Cell.Yellow, Cell.Yellow],
        [Cell.Green, Cell.Green, Cell.Green, Cell.Green],
        [Cell.Purple, Cell.Purple, Cell.Purple, Cell.Purple],
        [Cell.Red, Cell.Red, Cell.Red, Cell.Red]
    ];

    private static readonly Point[][] Shapes =
    [
        [new(0, 1), new(1, 1), new(2, 1), new(3, 1)],
        [new(0, 0), new(0, 1), new(1, 1), new(2, 1)],
        [new(2, 0), new(0, 1), new(1, 1), new(2, 1)],
        [new(1, 0), new(2, 0), new(1, 1), new(2, 1)],
        [new(1, 0), new(2, 0), new(0, 1), new(1, 1)],
        [new(1, 0), new(0, 1), new(1, 1), new(2, 1)],
        [new(0, 0), new(1, 0), new(1, 1), new(2, 1)]
    ];

    private readonly Random _random = new();
    private readonly Cell[,] _board = new Cell[Rows, Columns];
    private ActivePiece _piece;
    private int _nextPieceIndex;

    public TetrisGame()
    {
        Reset();
    }

    public int Score { get; private set; }
    public int Lines { get; private set; }
    public int Level => Lines / 10 + 1;
    public bool IsGameOver { get; private set; }
    public bool IsPaused { get; private set; }

    public Cell GetCell(int row, int column)
    {
        foreach (var point in _piece.Blocks)
        {
            var x = _piece.X + point.X;
            var y = _piece.Y + point.Y;
            if (x == column && y == row)
            {
                return _piece.Color;
            }
        }

        return _board[row, column];
    }

    public Cell GetNextCell(int row, int column)
    {
        foreach (var point in Shapes[_nextPieceIndex])
        {
            if (point.X == column && point.Y == row)
            {
                return Pieces[_nextPieceIndex][0];
            }
        }

        return Cell.Empty;
    }

    public void Reset()
    {
        Array.Clear(_board);
        Score = 0;
        Lines = 0;
        IsGameOver = false;
        IsPaused = false;
        _nextPieceIndex = NextPieceIndex();
        SpawnPiece();
    }

    public void TogglePause()
    {
        if (!IsGameOver)
        {
            IsPaused = !IsPaused;
        }
    }

    public void Tick()
    {
        if (IsGameOver || IsPaused)
        {
            return;
        }

        if (!TryMove(0, 1))
        {
            LockPiece();
            ClearLines();
            SpawnPiece();
        }
    }

    public bool TryMove(int dx, int dy)
    {
        if (IsGameOver || IsPaused)
        {
            return false;
        }

        var moved = _piece with { X = _piece.X + dx, Y = _piece.Y + dy };
        if (!CanPlace(moved))
        {
            return false;
        }

        _piece = moved;
        return true;
    }

    public void HardDrop()
    {
        if (IsGameOver || IsPaused)
        {
            return;
        }

        while (TryMove(0, 1))
        {
            Score += 2;
        }

        Tick();
    }

    public void Rotate()
    {
        if (IsGameOver || IsPaused || _piece.Color == Cell.Yellow)
        {
            return;
        }

        var rotatedBlocks = _piece.Blocks
            .Select(point => new Point(3 - point.Y, point.X))
            .ToArray();

        foreach (var xOffset in new[] { 0, -1, 1, -2, 2 })
        {
            var rotated = _piece with { X = _piece.X + xOffset, Blocks = rotatedBlocks };
            if (CanPlace(rotated))
            {
                _piece = rotated;
                return;
            }
        }
    }

    private void SpawnPiece()
    {
        var index = _nextPieceIndex;
        _nextPieceIndex = NextPieceIndex();
        _piece = new ActivePiece(3, -1, Pieces[index][0], Shapes[index]);

        if (!CanPlace(_piece))
        {
            IsGameOver = true;
        }
    }

    private int NextPieceIndex()
    {
        return _random.Next(Shapes.Length);
    }

    private bool CanPlace(ActivePiece piece)
    {
        foreach (var point in piece.Blocks)
        {
            var x = piece.X + point.X;
            var y = piece.Y + point.Y;

            if (x < 0 || x >= Columns || y >= Rows)
            {
                return false;
            }

            if (y >= 0 && _board[y, x] != Cell.Empty)
            {
                return false;
            }
        }

        return true;
    }

    private void LockPiece()
    {
        foreach (var point in _piece.Blocks)
        {
            var x = _piece.X + point.X;
            var y = _piece.Y + point.Y;
            if (y >= 0)
            {
                _board[y, x] = _piece.Color;
            }
        }
    }

    private void ClearLines()
    {
        var cleared = 0;

        for (var row = Rows - 1; row >= 0; row--)
        {
            var full = true;
            for (var column = 0; column < Columns; column++)
            {
                if (_board[row, column] == Cell.Empty)
                {
                    full = false;
                    break;
                }
            }

            if (!full)
            {
                continue;
            }

            cleared++;
            for (var moveRow = row; moveRow > 0; moveRow--)
            {
                for (var column = 0; column < Columns; column++)
                {
                    _board[moveRow, column] = _board[moveRow - 1, column];
                }
            }

            for (var column = 0; column < Columns; column++)
            {
                _board[0, column] = Cell.Empty;
            }

            row++;
        }

        if (cleared == 0)
        {
            return;
        }

        Lines += cleared;
        Score += cleared switch
        {
            1 => 100,
            2 => 300,
            3 => 500,
            _ => 800
        } * Level;
    }

    private readonly record struct ActivePiece(int X, int Y, Cell Color, Point[] Blocks);

    private readonly record struct Point(int X, int Y);
}
