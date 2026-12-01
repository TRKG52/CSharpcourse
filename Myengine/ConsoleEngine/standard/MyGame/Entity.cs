namespace ConsoleEngine;

public abstract class Entity : GameObject, IDamageable
{
    public float VelocityX { get; set; }
    public float VelocityY { get; set; }
    public float Gravity { get; set; } = 36f;
    public int Hp { get; protected set; }
    public bool IsAlive => Hp > 0;

    protected Entity(float x, float y, float width, float height, int hp)
        : base(x, y, width, height)
    {
        Hp = hp;
    }

    protected void ApplyGravity(float deltaTime)
    {
        VelocityY += Gravity * deltaTime;
    }

    protected void Move(float deltaTime)
    {
        X += VelocityX * deltaTime;
        Y += VelocityY * deltaTime;
    }

    public virtual void TakeDamage(int amount)
    {
        Hp = Math.Max(0, Hp - amount);
        if (Hp == 0) IsActive = false;
    }
}
