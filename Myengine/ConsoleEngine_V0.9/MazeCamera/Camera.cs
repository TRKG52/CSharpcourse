namespace MazeCamera;
public sealed class Camera
{
    public int X { get; private set; }
    public int Y { get; private set; }
    public int Width { get; private set; }
    public int Height { get; private set; }
    public void Follow(Point player, TileMap map, int width, int height)
    {
        Width = Math.Min(width,map.Width); Height = Math.Min(height,map.Height);
        X = Math.Clamp(player.X-Width/2,0,map.Width-Width);
        Y = Math.Clamp(player.Y-Height/2,0,map.Height-Height);
    }
}
