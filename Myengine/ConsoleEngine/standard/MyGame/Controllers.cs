namespace ConsoleEngine;

public class CoyoteTimeController : IUpdatable
{
    public float MaxCoyoteTimeMs { get; set; }
    public float RemainingTimeMs { get; private set; }
    public bool IsCoyoteActive => RemainingTimeMs > 0f;

    public CoyoteTimeController(float maxCoyoteTimeMs = 0f)
    {
        MaxCoyoteTimeMs = maxCoyoteTimeMs;
    }

    public void Reset() => RemainingTimeMs = 0f;
    public void OnLeftGround() => RemainingTimeMs = MaxCoyoteTimeMs;
    public void ConsumeJump() => RemainingTimeMs = 0f;

    public void Update(float deltaTime)
    {
        if (RemainingTimeMs > 0f)
            RemainingTimeMs = Math.Max(0f, RemainingTimeMs - deltaTime * 1000f);
    }
}

public class InputBufferController : IUpdatable
{
    public float MaxBufferTimeMs { get; set; }
    public float BufferTimerMs { get; private set; }
    public bool HasBufferedInput => BufferTimerMs > 0f;

    public InputBufferController(float maxBufferTimeMs = 120f)
    {
        MaxBufferTimeMs = maxBufferTimeMs;
    }

    public void BufferJump() => BufferTimerMs = MaxBufferTimeMs;
    public void ConsumeBuffer() => BufferTimerMs = 0f;

    public void Update(float deltaTime)
    {
        if (BufferTimerMs > 0f)
            BufferTimerMs = Math.Max(0f, BufferTimerMs - deltaTime * 1000f);
    }
}
