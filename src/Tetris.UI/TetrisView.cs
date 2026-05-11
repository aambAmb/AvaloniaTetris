using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Tetris.Core;

namespace Tetris.UI;

public sealed class TetrisView : UserControl
{
    private readonly TetrisGame _game = new();
    private readonly Border[,] _cells = new Border[TetrisGame.Rows, TetrisGame.Columns];
    private readonly Border[,] _nextCells = new Border[TetrisGame.PreviewSize, TetrisGame.PreviewSize];
    private readonly TextBlock _score = new();
    private readonly TextBlock _lines = new();
    private readonly TextBlock _level = new();
    private readonly TextBlock _status = new();
    private readonly DispatcherTimer _timer = new();

    public TetrisView()
    {
        Focusable = true;
        Background = Brush.Parse("#111318");
        Content = BuildLayout();

        _timer.Interval = TimeSpan.FromMilliseconds(520);
        _timer.Tick += (_, _) =>
        {
            _game.Tick();
            _timer.Interval = TimeSpan.FromMilliseconds(Math.Max(110, 560 - (_game.Level * 45)));
            Render();
        };
        _timer.Start();

        KeyDown += OnKeyDown;
        AttachedToVisualTree += (_, _) => Focus();
        Render();
    }

    private Control BuildLayout()
    {
        var root = new Grid
        {
            RowDefinitions = new RowDefinitions("Auto,*,Auto"),
            Margin = new Thickness(16),
            RowSpacing = 14
        };

        var stats = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("*,*,*,92"),
            ColumnSpacing = 8
        };
        stats.Children.Add(Stat("Score", _score, 0));
        stats.Children.Add(Stat("Lines", _lines, 1));
        stats.Children.Add(Stat("Level", _level, 2));
        stats.Children.Add(BuildNextPreview());
        root.Children.Add(stats);

        var boardFrame = new Border
        {
            Background = Brush.Parse("#1B1F29"),
            BorderBrush = Brush.Parse("#303747"),
            BorderThickness = new Thickness(2),
            Padding = new Thickness(8),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Stretch,
            MaxWidth = 430,
            Child = BuildBoard()
        };
        Grid.SetRow(boardFrame, 1);
        root.Children.Add(boardFrame);

        var controls = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("*,*,*,*,*,*"),
            ColumnSpacing = 8
        };
        controls.Children.Add(ControlButton("Left", 0, () => _game.TryMove(-1, 0)));
        controls.Children.Add(ControlButton("Turn", 1, _game.Rotate));
        controls.Children.Add(ControlButton("Right", 2, () => _game.TryMove(1, 0)));
        controls.Children.Add(ControlButton("Down", 3, () => _game.TryMove(0, 1)));
        controls.Children.Add(ControlButton("Drop", 4, _game.HardDrop));
        controls.Children.Add(ControlButton("Pause", 5, _game.TogglePause));

        var bottom = new Grid
        {
            RowDefinitions = new RowDefinitions("Auto,Auto"),
            RowSpacing = 10
        };
        bottom.Children.Add(controls);

        var footer = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("*,Auto"),
            ColumnSpacing = 10
        };
        Grid.SetRow(footer, 1);
        footer.Children.Add(_status);
        var restart = ControlButton("Restart", 1, _game.Reset);
        restart.MinWidth = 96;
        Grid.SetColumn(restart, 1);
        footer.Children.Add(restart);
        bottom.Children.Add(footer);

        Grid.SetRow(bottom, 2);
        root.Children.Add(bottom);

        return root;
    }

    private Grid BuildBoard()
    {
        var board = new Grid
        {
            RowDefinitions = new RowDefinitions(string.Join(',', Enumerable.Repeat("*", TetrisGame.Rows))),
            ColumnDefinitions = new ColumnDefinitions(string.Join(',', Enumerable.Repeat("*", TetrisGame.Columns))),
            Width = 360,
            Height = 640,
            MaxWidth = 360,
            MaxHeight = 640
        };

        for (var row = 0; row < TetrisGame.Rows; row++)
        {
            for (var column = 0; column < TetrisGame.Columns; column++)
            {
                var cell = new Border
                {
                    Margin = new Thickness(2),
                    CornerRadius = new CornerRadius(3),
                    Background = CellBrush(Cell.Empty)
                };
                Grid.SetRow(cell, row);
                Grid.SetColumn(cell, column);
                board.Children.Add(cell);
                _cells[row, column] = cell;
            }
        }

        return board;
    }

    private Border BuildNextPreview()
    {
        var preview = new Grid
        {
            RowDefinitions = new RowDefinitions(string.Join(',', Enumerable.Repeat("*", TetrisGame.PreviewSize))),
            ColumnDefinitions = new ColumnDefinitions(string.Join(',', Enumerable.Repeat("*", TetrisGame.PreviewSize))),
            Width = 56,
            Height = 56,
            HorizontalAlignment = HorizontalAlignment.Center
        };

        for (var row = 0; row < TetrisGame.PreviewSize; row++)
        {
            for (var column = 0; column < TetrisGame.PreviewSize; column++)
            {
                var cell = new Border
                {
                    Margin = new Thickness(1),
                    CornerRadius = new CornerRadius(2),
                    Background = CellBrush(Cell.Empty)
                };
                Grid.SetRow(cell, row);
                Grid.SetColumn(cell, column);
                preview.Children.Add(cell);
                _nextCells[row, column] = cell;
            }
        }

        var border = new Border
        {
            Background = Brush.Parse("#1B1F29"),
            BorderBrush = Brush.Parse("#303747"),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(6),
            Padding = new Thickness(8, 6),
            Child = new StackPanel
            {
                Spacing = 4,
                Children =
                {
                    new TextBlock
                    {
                        Text = "Next",
                        Foreground = Brush.Parse("#929BAC"),
                        FontSize = 12,
                        HorizontalAlignment = HorizontalAlignment.Center
                    },
                    preview
                }
            }
        };
        Grid.SetColumn(border, 3);
        return border;
    }

    private static Border Stat(string label, TextBlock value, int column)
    {
        value.Foreground = Brushes.White;
        value.FontSize = 24;
        value.FontWeight = FontWeight.SemiBold;

        var border = new Border
        {
            Background = Brush.Parse("#1B1F29"),
            BorderBrush = Brush.Parse("#303747"),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(6),
            Padding = new Thickness(12, 8),
            Child = new StackPanel
            {
                Spacing = 2,
                Children =
                {
                    new TextBlock
                    {
                        Text = label,
                        Foreground = Brush.Parse("#929BAC"),
                        FontSize = 12
                    },
                    value
                }
            }
        };
        Grid.SetColumn(border, column);
        return border;
    }

    private Button ControlButton(string text, int column, Action action)
    {
        var button = new Button
        {
            Content = text,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            HorizontalContentAlignment = HorizontalAlignment.Center,
            MinHeight = 46,
            Padding = new Thickness(8, 0),
            FontSize = 14,
            FontWeight = FontWeight.SemiBold
        };
        button.Click += (_, _) =>
        {
            action();
            Focus();
            Render();
        };
        Grid.SetColumn(button, column);
        return button;
    }

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        switch (e.Key)
        {
            case Key.Left:
                _game.TryMove(-1, 0);
                break;
            case Key.Right:
                _game.TryMove(1, 0);
                break;
            case Key.Down:
                _game.TryMove(0, 1);
                break;
            case Key.Up:
                _game.Rotate();
                break;
            case Key.Space:
                _game.HardDrop();
                break;
            case Key.P:
                _game.TogglePause();
                break;
            default:
                if (e.PhysicalKey == PhysicalKey.R || string.Equals(e.KeySymbol, "r", StringComparison.OrdinalIgnoreCase))
                {
                    _game.Reset();
                    break;
                }

                if (e.PhysicalKey == PhysicalKey.P || string.Equals(e.KeySymbol, "p", StringComparison.OrdinalIgnoreCase))
                {
                    _game.TogglePause();
                    break;
                }

                return;
        }

        e.Handled = true;
        Render();
    }

    private void Render()
    {
        for (var row = 0; row < TetrisGame.Rows; row++)
        {
            for (var column = 0; column < TetrisGame.Columns; column++)
            {
                _cells[row, column].Background = CellBrush(_game.GetCell(row, column));
            }
        }

        for (var row = 0; row < TetrisGame.PreviewSize; row++)
        {
            for (var column = 0; column < TetrisGame.PreviewSize; column++)
            {
                _nextCells[row, column].Background = CellBrush(_game.GetNextCell(row, column));
            }
        }

        _score.Text = _game.Score.ToString();
        _lines.Text = _game.Lines.ToString();
        _level.Text = _game.Level.ToString();
        _status.Text = _game.IsGameOver
            ? "Game over. Press Restart."
            : _game.IsPaused
                ? "Paused"
                : "Keyboard: arrows, Space, P, R";
        _status.Foreground = _game.IsGameOver
            ? Brush.Parse("#FF6B6B")
            : _game.IsPaused
                ? Brush.Parse("#E8D56F")
                : Brush.Parse("#C4CAD6");
        _status.FontSize = 15;
        _status.FontWeight = FontWeight.SemiBold;
        _status.VerticalAlignment = VerticalAlignment.Center;
    }

    private static IBrush CellBrush(Cell cell)
    {
        return cell switch
        {
            Cell.Cyan => Brush.Parse("#39D7F2"),
            Cell.Blue => Brush.Parse("#477BFF"),
            Cell.Orange => Brush.Parse("#F29B38"),
            Cell.Yellow => Brush.Parse("#F3DD47"),
            Cell.Green => Brush.Parse("#5BD779"),
            Cell.Purple => Brush.Parse("#AE72F2"),
            Cell.Red => Brush.Parse("#F25D6A"),
            _ => Brush.Parse("#252B36")
        };
    }
}
