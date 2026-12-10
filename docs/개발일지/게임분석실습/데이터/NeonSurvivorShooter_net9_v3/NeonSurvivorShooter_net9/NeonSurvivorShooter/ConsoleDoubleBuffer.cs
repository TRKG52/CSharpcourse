using System.Text;

namespace NeonSurvivorShooter;

public class ConsoleDoubleBuffer
{
    public int Width { get; private set; }
    public int Height { get; private set; }

    public double LogicalWidth => Width / 2.0;
    public double LogicalHeight => Height;

    private char[,] _frontChars;
    private ConsoleColor[,] _frontFg;
    private ConsoleColor[,] _frontBg;

    private char[,] _backChars;
    private ConsoleColor[,] _backFg;
    private ConsoleColor[,] _backBg;

    public ConsoleDoubleBuffer(int width, int height)
    {
        Width = Math.Max(40, width);
        Height = Math.Max(20, height);

        _frontChars = new char[Width, Height];
        _frontFg = new ConsoleColor[Width, Height];
        _frontBg = new ConsoleColor[Width, Height];

        _backChars = new char[Width, Height];
        _backFg = new ConsoleColor[Width, Height];
        _backBg = new ConsoleColor[Width, Height];

        InvalidateFrontBuffer();
        ClearBackBuffer();
    }

    public void Resize(int newWidth, int newHeight)
    {
        newWidth = Math.Max(40, newWidth);
        newHeight = Math.Max(20, newHeight);
        if (newWidth == Width && newHeight == Height) return;

        Width = newWidth;
        Height = newHeight;

        _frontChars = new char[Width, Height];
        _frontFg = new ConsoleColor[Width, Height];
        _frontBg = new ConsoleColor[Width, Height];

        _backChars = new char[Width, Height];
        _backFg = new ConsoleColor[Width, Height];
        _backBg = new ConsoleColor[Width, Height];

        Console.Clear();
        InvalidateFrontBuffer();
        ClearBackBuffer();
    }

    private void InvalidateFrontBuffer()
    {
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                _frontChars[x, y] = '\0';
                _frontFg[x, y] = ConsoleColor.Black;
                _frontBg[x, y] = ConsoleColor.Black;
            }
        }
    }

    public void ClearBackBuffer(ConsoleColor bg = ConsoleColor.Black)
    {
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                _backChars[x, y] = ' ';
                _backFg[x, y] = ConsoleColor.Gray;
                _backBg[x, y] = bg;
            }
        }
    }

    public void SetRawCell(int x, int y, char c, ConsoleColor fg = ConsoleColor.White, ConsoleColor bg = ConsoleColor.Black)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height) return;
        _backChars[x, y] = c;
        _backFg[x, y] = fg;
        _backBg[x, y] = bg;
    }

    public void DrawLogicalPoint(double lx, double ly, string twoCharGlyph, ConsoleColor fg = ConsoleColor.White, ConsoleColor bg = ConsoleColor.Black)
    {
        int rx = (int)Math.Round(lx * 2.0);
        int ry = (int)Math.Round(ly);

        char c1 = twoCharGlyph.Length > 0 ? twoCharGlyph[0] : ' ';
        char c2 = twoCharGlyph.Length > 1 ? twoCharGlyph[1] : c1;

        SetRawCell(rx, ry, c1, fg, bg);
        SetRawCell(rx + 1, ry, c2, fg, bg);
    }

    public void DrawLogicalCircle(double cx, double cy, double radius, char glyph, ConsoleColor fg, bool filled = false)
    {
        int minY = (int)Math.Floor(cy - radius);
        int maxY = (int)Math.Ceiling(cy + radius);
        int minX = (int)Math.Floor((cx - radius) * 2.0);
        int maxX = (int)Math.Ceiling((cx + radius) * 2.0);

        for (int py = minY; py <= maxY; py++)
        {
            for (int px = minX; px <= maxX; px++)
            {
                double dx = (px / 2.0) - cx;
                double dy = py - cy;
                double dist = Math.Sqrt(dx * dx + dy * dy);

                if (filled)
                {
                    if (dist <= radius)
                        SetRawCell(px, py, glyph, fg);
                }
                else
                {
                    if (Math.Abs(dist - radius) <= 0.45)
                        SetRawCell(px, py, glyph, fg);
                }
            }
        }
    }

    public void DrawText(int x, int y, string text, ConsoleColor fg = ConsoleColor.White, ConsoleColor bg = ConsoleColor.Black)
    {
        for (int i = 0; i < text.Length; i++)
        {
            SetRawCell(x + i, y, text[i], fg, bg);
        }
    }

    public void DrawBox(int x, int y, int w, int h, ConsoleColor borderFg = ConsoleColor.Cyan, ConsoleColor fillBg = ConsoleColor.DarkBlue)
    {
        for (int dy = 0; dy < h; dy++)
        {
            for (int dx = 0; dx < w; dx++)
            {
                char ch = ' ';
                ConsoleColor fg = borderFg;
                if (dy == 0 && dx == 0) ch = '+';
                else if (dy == 0 && dx == w - 1) ch = '+';
                else if (dy == h - 1 && dx == 0) ch = '+';
                else if (dy == h - 1 && dx == w - 1) ch = '+';
                else if (dy == 0 || dy == h - 1) ch = '-';
                else if (dx == 0 || dx == w - 1) ch = '|';

                SetRawCell(x + dx, y + dy, ch, fg, fillBg);
            }
        }
    }

    public void Present()
    {
        ConsoleColor currentFg = Console.ForegroundColor;
        ConsoleColor currentBg = Console.BackgroundColor;

        for (int y = 0; y < Height; y++)
        {
            int x = 0;
            while (x < Width)
            {
                if (_backChars[x, y] == _frontChars[x, y] &&
                    _backFg[x, y] == _frontFg[x, y] &&
                    _backBg[x, y] == _frontBg[x, y])
                {
                    x++;
                    continue;
                }

                ConsoleColor runFg = _backFg[x, y];
                ConsoleColor runBg = _backBg[x, y];
                int startX = x;
                var sb = new StringBuilder();

                while (x < Width &&
                       _backFg[x, y] == runFg &&
                       _backBg[x, y] == runBg &&
                       (_backChars[x, y] != _frontChars[x, y] ||
                        _backFg[x, y] != _frontFg[x, y] ||
                        _backBg[x, y] != _frontBg[x, y]))
                {
                    sb.Append(_backChars[x, y]);
                    _frontChars[x, y] = _backChars[x, y];
                    _frontFg[x, y] = runFg;
                    _frontBg[x, y] = runBg;
                    x++;
                }

                try
                {
                    Console.SetCursorPosition(startX, y);
                    if (currentFg != runFg)
                    {
                        Console.ForegroundColor = runFg;
                        currentFg = runFg;
                    }
                    if (currentBg != runBg)
                    {
                        Console.BackgroundColor = runBg;
                        currentBg = runBg;
                    }
                    Console.Write(sb.ToString());
                }
                catch
                {
                }
            }
        }
    }
}
