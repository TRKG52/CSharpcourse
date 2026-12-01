using System;
using System.Collections.Generic;

namespace ConsoleEngine;

public class Player : Entity, IJumpable
{
    public CoyoteTimeController CoyoteController { get; } = new CoyoteTimeController();
    public InputBufferController BufferController { get; } = new InputBufferController();

    public float MoveSpeed { get; set; } = 14f;
    public float JumpForce { get; set; } = -15f;
    public bool IsGrounded { get; private set; }
    public bool ReachedGoal { get; private set; }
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
        VelocityX = 0f;

        if (keyboard.WasPressed(ConsoleKey.LeftArrow) || keyboard.WasPressed(ConsoleKey.A))
            VelocityX = -MoveSpeed;
        if (keyboard.WasPressed(ConsoleKey.RightArrow) || keyboard.WasPressed(ConsoleKey.D))
            VelocityX = MoveSpeed;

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

        if (X < 0f) X = 0f;
        if (X + Width > _screenWidth) X = _screenWidth - Width;

        IsGrounded = false;
        foreach (var platform in platforms)
        {
            if (!platform.IsActive) continue;

            if (Bounds.Intersects(platform.Bounds))
            {
                if (platform.Type == PlatformType.Goal)
                {
                    ReachedGoal = true;
                    return;
                }

                if (VelocityY >= 0f && prevBottom <= platform.GetTopSurface() + 0.35f)
                {
                    Y = platform.GetTopSurface() - Height;
                    VelocityY = 0f;
                    IsGrounded = true;
                }
                else if (!platform.IsOneWay && VelocityY < 0f && Y >= platform.Bounds.Bottom - 0.35f)
                {
                    Y = platform.Bounds.Bottom;
                    VelocityY = 0f;
                }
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
            if (VelocityY > 0f && (Y + Height) <= enemy.Y + 0.6f)
            {
                enemy.OnStomped();
                VelocityY = JumpForce * 0.7f;
            }
            else
            {
                TakeDamage(1);
                VelocityY = JumpForce * 0.5f;
                X = Math.Max(0f, X - 2f);
            }
        }
    }

    public override void Render(Screen screen)
    {
        if (!IsActive) return;
        screen.Draw((int)X, (int)Y, '@');
    }
}
