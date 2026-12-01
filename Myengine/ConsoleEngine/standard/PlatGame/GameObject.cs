namespace ConsoleEngine;

public abstract class GameObject : IUpdatable, ICollidable
{
    public float X { get; set; }
    public float Y { get; set; }
    public float Width { get; set; }
    public float Height { get; set; }
    public bool IsActive { get; set; } = true;

    public RectF Bounds => new RectF(X, Y, Width, Height);

    protected GameObject(float x, float y, float width, float height)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
    }

    public abstract void Update(float deltaTime);

    public virtual void OnCollision(ICollidable other) { }

    public abstract void Render(Screen screen);
}
