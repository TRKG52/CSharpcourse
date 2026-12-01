namespace ConsoleEngine;

public abstract class Entity : GameObject, IDamageable
{
    public float VelocityX { get; set; }
    public float VelocityY { get; set; }
    public float Gravity { get; set; } = 32f;
    public int Hp { get; protected set; }
    public bool IsAlive => Hp > 0;

    protected Entity(float x, float y, float width, float height, int maxHp)
        : base(x, y, width, height)
    {
        Hp = maxHp;
    }

    public virtual void ApplyGravity(float deltaTime)
    {
        VelocityY += Gravity * deltaTime;
    }

    public virtual void Move(float deltaTime)
    {
        X += VelocityX * deltaTime;
        Y += VelocityY * deltaTime;
    }

    public virtual void TakeDamage(int amount)
    {
        if (!IsAlive) return;
        Hp -= amount;
        if (Hp <= 0)
        {
            Hp = 0;
            IsActive = false;
        }
    }
}
