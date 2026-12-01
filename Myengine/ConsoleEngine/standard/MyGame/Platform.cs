namespace ConsoleEngine;

public enum PlatformType
{
    Normal,
    OneWay,
    Spring
}

public class Platform : GameObject
{
    public PlatformType Type { get; }
    public bool IsOneWay => Type == PlatformType.OneWay || Type == PlatformType.Spring;

    public Platform(float x, float y, float width, float height, PlatformType type = PlatformType.OneWay)
        : base(x, y, width, height)
    {
        Type = type;
    }

    public float GetTopSurface() => Y;

    public override void Update(float deltaTime) { }

    public override void Render(Screen screen)
    {
        if (!IsActive) return;
        char tile = Type switch
        {
            PlatformType.Normal => '#',
            PlatformType.Spring => '^',
            _ => '='
        };

        int startX = (int)MathF.Round(X);
        int startY = (int)MathF.Round(Y);
        int w = (int)MathF.Round(Width);
        int h = (int)MathF.Round(Height);

        for (int dy = 0; dy < h; dy++)
            for (int dx = 0; dx < w; dx++)
                screen.Draw(startX + dx, startY + dy, tile);
    }
}
