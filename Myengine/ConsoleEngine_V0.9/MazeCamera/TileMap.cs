namespace MazeCamera;
public enum Tile { Wall, Floor, Exit }
public readonly record struct Point(int X, int Y);
public sealed class TileMap
{
    private readonly Tile[,] tiles;
    public int Width { get; }
    public int Height { get; }
    public Point Start => new(1, 1);
    public Point Exit => new(Width - 2, Height - 2);
    public TileMap(int width, int height)
    {
        if (width < 5 || height < 5 || width % 2 == 0 || height % 2 == 0) throw new ArgumentException("Use odd dimensions >= 5.");
        Width = width; Height = height; tiles = new Tile[height, width];
        Generate();
    }
    public Tile Get(int x, int y) => x >= 0 && y >= 0 && x < Width && y < Height ? tiles[y,x] : Tile.Wall;
    public bool CanWalk(Point p) => Get(p.X,p.Y) != Tile.Wall;
    private void Generate()
    {
        // Randomized depth-first search, explicit stack (recursive backtracking equivalent).
        Point[] directions = [new(2,0),new(-2,0),new(0,2),new(0,-2)];
        var stack = new Stack<Point>();
        stack.Push(Start); tiles[Start.Y,Start.X] = Tile.Floor;
        while (stack.Count > 0)
        {
            Point p = stack.Peek();
            var choices = new List<Point>();
            foreach (var d in directions)
            {
                var n = new Point(p.X+d.X,p.Y+d.Y);
                if (n.X > 0 && n.Y > 0 && n.X < Width-1 && n.Y < Height-1 && Get(n.X,n.Y)==Tile.Wall) choices.Add(n);
            }
            if (choices.Count == 0) { stack.Pop(); continue; }
            Point next = choices[Random.Shared.Next(choices.Count)];
            tiles[(p.Y+next.Y)/2,(p.X+next.X)/2] = Tile.Floor;
            tiles[next.Y,next.X] = Tile.Floor;
            stack.Push(next);
        }
        tiles[Exit.Y,Exit.X] = Tile.Exit;
    }
}
