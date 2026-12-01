using System;
using System.Collections.Generic;

namespace ConsoleEngine;

public class FrameStats
{
    private readonly Queue<float> _samples = new Queue<float>();
    private float _sum;

    public float Average => _samples.Count > 0 ? _sum / _samples.Count : 0f;

    public void Add(float sample)
    {
        _samples.Enqueue(sample);
        _sum += sample;
        if (_samples.Count > 30)
        {
            _sum -= _samples.Dequeue();
        }
    }
}

public interface ICommand
{
    void Execute();
}

public class KeyMap
{
    private readonly Dictionary<ConsoleKey, ICommand> _bindings = new Dictionary<ConsoleKey, ICommand>();

    public void Bind(ConsoleKey key, ICommand command) => _bindings[key] = command;

    public void Rebind(ConsoleKey oldKey, ConsoleKey newKey)
    {
        if (_bindings.TryGetValue(oldKey, out var cmd))
        {
            _bindings.Remove(oldKey);
            _bindings[newKey] = cmd;
        }
    }

    public bool Handle(ConsoleKey key)
    {
        if (_bindings.TryGetValue(key, out var cmd))
        {
            cmd.Execute();
            return true;
        }
        return false;
    }
}
