using System;
using System.Text;

// Shape 객체를 배치하고 콘솔에 렌더링하는 캔버스 클래스
class AsciiCanvas
{
    private readonly char[,] _buffer;

    public int Width { get; }
    public int Height { get; }

    public AsciiCanvas(int width, int height)
    {
        Width = width;
        Height = height;
        _buffer = new char[height, width];
        Clear();
    }

    /// <summary>캔버스를 모두 공백(' ')으로 초기화한다.</summary>
    public void Clear()
    {
        for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++)
                _buffer[y, x] = ' ';
    }

    /// <summary>지정한 왼쪽 위 좌표(startX, startY)에 Shape를 그린다. 공백은 기존 글자를 덮어쓰지 않는다.</summary>
    public void Draw(Shape shape, int startX, int startY)
    {
        for (int y = 0; y < shape.Height; y++)
        {
            for (int x = 0; x < shape.Width; x++)
            {
                if (!shape.IsFilled(x, y)) continue;

                int targetX = startX + x;
                int targetY = startY + y;

                if (targetX < 0 || targetX >= Width || targetY < 0 || targetY >= Height)
                    continue;

                _buffer[targetY, targetX] = shape.GetChar(x, y);
            }
        }
    }

    /// <summary>현재 캔버스 상태를 콘솔에 출력한다.</summary>
    public void Render()
    {
        Console.WriteLine(ToString());
    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                sb.Append(_buffer[y, x]);
            }
            sb.AppendLine();
        }
        return sb.ToString();
    }
}
