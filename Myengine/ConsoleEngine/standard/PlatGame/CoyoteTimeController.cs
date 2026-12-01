using System;

namespace ConsoleEngine;

public class CoyoteTimeController : IUpdatable
{
    public float MaxCoyoteTimeMs { get; set; } = 0f;
    public float RemainingTimeMs { get; private set; }
    public bool IsCoyoteActive => RemainingTimeMs > 0f;

    public void Reset()
    {
        RemainingTimeMs = 0f;
    }

    public void OnLeftGround()
    {
        RemainingTimeMs = MaxCoyoteTimeMs;
    }

    public bool ConsumeJump()
    {
        if (IsCoyoteActive)
        {
            RemainingTimeMs = 0f;
            return true;
        }
        return false;
    }

    public void Update(float deltaTime)
    {
        if (RemainingTimeMs > 0f)
        {
            RemainingTimeMs = Math.Max(0f, RemainingTimeMs - (deltaTime * 1000f));
        }
    }
}
