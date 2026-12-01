using System;
using System.Diagnostics;
using System.Threading;

namespace ConsoleEngine;

public abstract class GameBase
{
    public const float MaxDeltaTime = 0.1f;

    private readonly Screen _screen;
    private readonly int _frameMs;
    private readonly FrameStats _frameStats = new FrameStats();
    private readonly FrameStats _workStats = new FrameStats();
    private readonly InputState _keyboard = new InputState();
    private readonly KeyMap _keys = new KeyMap();
    private bool _quitRequested;

    protected InputState Keyboard => _keyboard;
    protected KeyMap Keys => _keys;

    protected GameBase(int width, int height, int framesPerSecond = 20)
    {
        _screen = new Screen(width, height);
        _frameMs = 1000 / framesPerSecond;
    }

    public bool ShowStats { get; set; }

    public void Run()
    {
        Console.CursorVisible = false;
        Console.Clear();
        var watch = Stopwatch.StartNew();
        float deltaTime = _frameMs / 1000f;
        while (true)
        {
            watch.Restart();
            _keyboard.BeginFrame();
            while (Console.KeyAvailable)
            {
                ConsoleKey key = Console.ReadKey(true).Key;
                _keyboard.Add(key);
                if (!_keys.Handle(key)) Input(key);
            }
            if (_quitRequested) break;
            Update(deltaTime);
            _screen.Clear();
            Render(_screen);
            if (ShowStats) DrawStats(_screen);
            _screen.Present();
            float work = (float)watch.Elapsed.TotalSeconds;
            _workStats.Add(work);
            int wait = _frameMs - (int)(work * 1000f);
            if (wait > 0) Thread.Sleep(wait);

            float frame = (float)watch.Elapsed.TotalSeconds;
            watch.Restart();
            _frameStats.Add(frame);
            deltaTime = ClampDeltaTime(frame);
        }
        Console.CursorVisible = true;
    }

    public static float ClampDeltaTime(float seconds)
    {
        if (seconds < 0f) return 0f;
        if (seconds > MaxDeltaTime) return MaxDeltaTime;
        return seconds;
    }

    private void DrawStats(Screen screen)
    {
        float average = _frameStats.Average;
        float fps = average > 0f ? 1f / average : 0f;
        string text = $"FPS {fps:0} W {_workStats.Average * 1000f:0.0}ms";
        screen.DrawText(screen.Width - text.Length, 0, text);
    }

    protected void Quit() { _quitRequested = true; }
    protected virtual void Input(ConsoleKey key) { }
    protected abstract void Update(float deltaTime);
    protected abstract void Render(Screen screen);
}
