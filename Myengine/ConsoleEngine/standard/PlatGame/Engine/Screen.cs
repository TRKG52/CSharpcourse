using System;
using System.Text;

namespace ConsoleEngine;

public class Screen
{
    public readonly int Width;
    public readonly int Height;
    private readonly char[,] _cells;
    private readonly StringBuilder _frame = new StringBuilder();

    public Screen(int width, int height)
    {
        Width = width;
        Height = height;
        _cells = new char[height, width];
        Clear();
    }

    public void Clear()
    {
        for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++)
                _cells[y, x] = ' ';
    }

    public void Draw(int x, int y, char c)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height) return;
        _cells[y, x] = c;
    }

    public char GetChar(int x, int y)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height) return ' ';
        return _cells[y, x];
    }

    public void DrawText(int x, int y, string text)
    {
        for (int i = 0; i < text.Length; i++) Draw(x + i, y, text[i]);
    }

    internal void Present()
    {
        _frame.Clear();
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++) _frame.Append(_cells[y, x]);
            _frame.Append('
');
        }
        Console.SetCursorPosition(0, 0);
        Console.Write(_frame.ToString());
    }
}
