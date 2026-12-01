namespace ConsoleEngine;

public class Enemy : Entity
{
    private readonly float _startX;
    private readonly float _patrolRange;
    private float _direction = 1f;
    public float MoveSpeed { get; set; } = 5f;

    public Enemy(float x, float y, float patrolRange)
        : base(x, y, 1f, 1f, 1)
    {
        _startX = x;
        _patrolRange = patrolRange;
    }

    public override void Update(float deltaTime)
    {
        if (!IsActive) return;
        X += _direction * MoveSpeed * deltaTime;
        if (X >= _startX + _patrolRange)
        {
            X = _startX + _patrolRange;
            _direction = -1f;
        }
        else if (X <= _startX)
        {
            X = _startX;
            _direction = 1f;
        }
    }

    public void OnStomped()
    {
        TakeDamage(Hp);
    }

    public override void Render(Screen screen)
    {
        if (!IsActive) return;
        screen.Draw((int)MathF.Round(X), (int)MathF.Round(Y), 'E');
    }
}
