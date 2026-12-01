namespace ConsoleEngine;

public class Player : Entity, IJumpable
{
    public CoyoteTimeController CoyoteController { get; } = new CoyoteTimeController(0f);
    public InputBufferController BufferController { get; } = new InputBufferController(120f);

    public float MoveSpeed { get; set; } = 18f;
    public float JumpForce { get; set; } = -18f;
    public bool IsGrounded { get; private set; }
    public bool CanJump => IsGrounded || CoyoteController.IsCoyoteActive;

    private bool _wasGrounded;
    private readonly int _screenWidth;
    private readonly int _screenHeight;

    public Player(float x, float y, int screenWidth, int screenHeight)
        : base(x, y, 1f, 1f, 3)
    {
        _screenWidth = screenWidth;
        _screenHeight = screenHeight;
    }

    public void HandleInput(InputState keyboard)
    {
        if (keyboard.WasPressed(ConsoleKey.LeftArrow) || keyboard.WasPressed(ConsoleKey.A))
            VelocityX = -MoveSpeed;
        else if (keyboard.WasPressed(ConsoleKey.RightArrow) || keyboard.WasPressed(ConsoleKey.D))
            VelocityX = MoveSpeed;
        else
            VelocityX = IsGrounded ? 0f : VelocityX * 0.88f;

        if (keyboard.WasPressed(ConsoleKey.Spacebar) || keyboard.WasPressed(ConsoleKey.UpArrow) || keyboard.WasPressed(ConsoleKey.W))
        {
            BufferController.BufferJump();
        }
    }

    public void Jump()
    {
        if (!CanJump) return;

        VelocityY = JumpForce;
        IsGrounded = false;
        CoyoteController.ConsumeJump();
        BufferController.ConsumeBuffer();
    }

    public void UpdateWithWorld(float deltaTime, List<Platform> platforms, List<Enemy> enemies)
    {
        if (!IsActive) return;

        _wasGrounded = IsGrounded;

        ApplyGravity(deltaTime);

        float prevBottom = Y + Height;
        Move(deltaTime);
        float currBottom = Y + Height;

        // 좌우 화면 랩어라운드 (반대편으로 넘어가기)
        if (X < 0f) X += _screenWidth;
        if (X >= _screenWidth) X -= _screenWidth;

        IsGrounded = false;
        foreach (var platform in platforms)
        {
            if (!platform.IsActive) continue;

            bool overlapX = (X + Width > platform.X + 0.15f) && (X < platform.X + platform.Width - 0.15f);
            float top = platform.GetTopSurface();

            if (overlapX && VelocityY >= 0f && prevBottom <= top + 0.45f && currBottom >= top)
            {
                Y = top - Height;
                IsGrounded = true;

                if (platform.Type == PlatformType.Spring)
                {
                    VelocityY = JumpForce * 1.45f;
                    IsGrounded = false;
                }
                else
                {
                    VelocityY = 0f;
                }
                break;
            }
        }

        if (_wasGrounded && !IsGrounded && VelocityY >= 0f)
        {
            CoyoteController.OnLeftGround();
        }
        else if (IsGrounded)
        {
            CoyoteController.Reset();
        }

        CoyoteController.Update(deltaTime);
        BufferController.Update(deltaTime);

        if (BufferController.HasBufferedInput && CanJump)
        {
            Jump();
        }

        foreach (var enemy in enemies)
        {
            if (!enemy.IsActive) continue;
            if (Bounds.Intersects(enemy.Bounds))
            {
                OnCollision(enemy);
            }
        }

        // 화면 아래로 추락 시 사망
        if (Y >= _screenHeight)
        {
            TakeDamage(Hp);
        }
    }

    public override void Update(float deltaTime)
    {
        ApplyGravity(deltaTime);
        Move(deltaTime);
    }

    public override void OnCollision(ICollidable other)
    {
        if (other is Enemy enemy && enemy.IsActive)
        {
            if (VelocityY > 0f && (Y + Height) <= enemy.Y + 0.7f)
            {
                enemy.OnStomped();
                VelocityY = JumpForce * 0.9f;
            }
            else
            {
                TakeDamage(1);
                VelocityY = JumpForce * 0.6f;
            }
        }
    }

    public override void Render(Screen screen)
    {
        if (!IsActive) return;
        screen.Draw((int)MathF.Round(X), (int)MathF.Round(Y), '@');
    }
}
