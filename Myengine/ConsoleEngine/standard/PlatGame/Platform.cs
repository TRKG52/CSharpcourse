namespace ConsoleEngine;

public enum PlatformType
{
    Normal,
    OneWay,
    Goal
}

public class Platform : GameObject
{
    public PlatformType Type { get; }
    public bool IsOneWay => Type == PlatformType.OneWay;

    public Platform(float x, float y, float width, float height, PlatformType type = PlatformType.Normal)
        : base(x, y, width, height)
    {
        Type = type;
    }

    public float GetTopSurface() => Y;

    public override void Update(float deltaTime) { }

    public override void Render(Screen screen)
    {
        char tile = Type switch
        {
            PlatformType.OneWay => '-',
            PlatformType.Goal => 'G',
            _ => '='
        };

        int startX = (int)X;
        int endX = (int)(X + Width);
        int startY = (int)Y;
        int endY = (int)(Y + Height);

        for (int py = startY; py < endY; py++)
        {
            for (int px = startX; px < endX; px++)
            {
                screen.Draw(px, py, tile);
            }
        }
    }
}
