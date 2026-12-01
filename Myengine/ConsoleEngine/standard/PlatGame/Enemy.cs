namespace ConsoleEngine;

public class Enemy : Entity
{
    public float PatrolMinX { get; }
    public float PatrolMaxX { get; }
    public float MoveSpeed { get; set; } = 4f;
    public int MoveDirection { get; private set; } = 1;

    public Enemy(float x, float y, float patrolRange)
        : base(x, y, 1f, 1f, 1)
    {
        PatrolMinX = x;
        PatrolMaxX = x + patrolRange;
    }

    public void Patrol()
    {
        VelocityX = MoveDirection * MoveSpeed;
        if (X <= PatrolMinX)
        {
            X = PatrolMinX;
            MoveDirection = 1;
        }
        else if (X >= PatrolMaxX)
        {
            X = PatrolMaxX;
            MoveDirection = -1;
        }
    }

    public void OnStomped()
    {
        TakeDamage(Hp);
    }

    public override void Update(float deltaTime)
    {
        if (!IsActive) return;
        Patrol();
        Move(deltaTime);
    }

    public override void Render(Screen screen)
    {
        if (!IsActive) return;
        screen.Draw((int)X, (int)Y, 'E');
    }
}
