using System;
using System.Collections.Generic;

namespace ConsoleEngine;

public class InputState
{
    private readonly List<ConsoleKey> _pressed = new List<ConsoleKey>();

    public bool WasPressed(ConsoleKey key) => _pressed.Contains(key);

    public int CountPressed(ConsoleKey key)
    {
        int count = 0;
        foreach (ConsoleKey k in _pressed)
            if (k == key) count++;
        return count;
    }

    internal void BeginFrame() => _pressed.Clear();
    internal void Add(ConsoleKey key) => _pressed.Add(key);
}
