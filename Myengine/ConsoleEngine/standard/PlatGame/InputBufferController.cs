using System;

namespace ConsoleEngine;

public class InputBufferController : IUpdatable
{
    public float MaxBufferTimeMs { get; set; } = 100f;
    public float BufferTimerMs { get; private set; }
    public bool HasBufferedInput => BufferTimerMs > 0f;

    public void BufferJump()
    {
        BufferTimerMs = MaxBufferTimeMs;
    }

    public bool ConsumeBuffer()
    {
        if (HasBufferedInput)
        {
            BufferTimerMs = 0f;
            return true;
        }
        return false;
    }

    public void Clear()
    {
        BufferTimerMs = 0f;
    }

    public void Update(float deltaTime)
    {
        if (BufferTimerMs > 0f)
        {
            BufferTimerMs = Math.Max(0f, BufferTimerMs - (deltaTime * 1000f));
        }
    }
}
