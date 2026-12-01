namespace ConsoleEngine;

public struct RectF
{
    public float X { get; set; }
    public float Y { get; set; }
    public float Width { get; set; }
    public float Height { get; set; }

    public float Left => X;
    public float Right => X + Width;
    public float Top => Y;
    public float Bottom => Y + Height;

    public RectF(float x, float y, float width, float height)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
    }

    public bool Intersects(RectF other)
    {
        return Left < other.Right &&
               Right > other.Left &&
               Top < other.Bottom &&
               Bottom > other.Top;
    }
}

public interface IUpdatable
{
    void Update(float deltaTime);
}

public interface ICollidable
{
    RectF Bounds { get; }
    void OnCollision(ICollidable other);
}

public interface IJumpable
{
    bool IsGrounded { get; }
    bool CanJump { get; }
    void Jump();
}

public interface IDamageable
{
    int Hp { get; }
    bool IsAlive { get; }
    void TakeDamage(int amount);
}
