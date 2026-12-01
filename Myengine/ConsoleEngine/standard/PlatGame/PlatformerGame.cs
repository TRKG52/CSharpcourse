using System;
using System.Collections.Generic;

namespace ConsoleEngine;

public class PlatformerGame : GameBase
{
    private const int ScreenWidth = 60;
    private const int ScreenHeight = 22;

    private Player _player = null!;
    private readonly List<Platform> _platforms = new List<Platform>();
    private readonly List<Enemy> _enemies = new List<Enemy>();
    private int _score;
    private bool _isGameOver;
    private bool _isClear;

    public PlatformerGame() : base(ScreenWidth, ScreenHeight, 20)
    {
        ShowStats = true;
        InitLevel();
    }

    private void InitLevel()
    {
        _platforms.Clear();
        _enemies.Clear();
        _score = 0;
        _isGameOver = false;
        _isClear = false;

        _player = new Player(2f, 17f, ScreenWidth, ScreenHeight);

        // 바닥 및 발판 배치
        _platforms.Add(new Platform(0f, 19f, 22f, 3f, PlatformType.Normal));
        _platforms.Add(new Platform(25f, 19f, 35f, 3f, PlatformType.Normal));

        // 1단/2단/3단 발판 (엣지 점프 구간 포함)
        _platforms.Add(new Platform(10f, 15f, 8f, 1f, PlatformType.OneWay));
        _platforms.Add(new Platform(22f, 12f, 9f, 1f, PlatformType.OneWay));
        _platforms.Add(new Platform(35f, 9f, 8f, 1f, PlatformType.Normal));
        _platforms.Add(new Platform(47f, 6f, 10f, 1f, PlatformType.Normal));

        // 골인 지점
        _platforms.Add(new Platform(54f, 4f, 2f, 2f, PlatformType.Goal));

        // 순찰 적 배치
        _enemies.Add(new Enemy(28f, 18f, 10f));
        _enemies.Add(new Enemy(36f, 8f, 5f));
    }

    protected override void Input(ConsoleKey key)
    {
        if (key == ConsoleKey.Escape)
        {
            Quit();
        }
    }

    protected override void Update(float deltaTime)
    {
        if (_isGameOver || _isClear)
        {
            if (Keyboard.WasPressed(ConsoleKey.R))
            {
                InitLevel();
            }
            return;
        }

        _player.HandleInput(Keyboard);
        _player.UpdateWithWorld(deltaTime, _platforms, _enemies);

        foreach (var enemy in _enemies)
        {
            bool wasAlive = enemy.IsAlive;
            enemy.Update(deltaTime);
            if (wasAlive && !enemy.IsAlive)
            {
                _score += 100;
            }
        }

        if (!_player.IsAlive)
        {
            _isGameOver = true;
        }
        else if (_player.ReachedGoal)
        {
            _isClear = true;
            _score += 500;
        }
    }

    protected override void Render(Screen screen)
    {
        foreach (var platform in _platforms)
        {
            platform.Render(screen);
        }

        foreach (var enemy in _enemies)
        {
            enemy.Render(screen);
        }

        _player.Render(screen);

        screen.DrawText(0, 0, $"HP:{_player.Hp} SCORE:{_score} | MOVE:A/D JUMP:SPACE");

        if (_isGameOver)
        {
            screen.DrawText(18, 10, "GAME OVER! Press R to Retry");
        }
        else if (_isClear)
        {
            screen.DrawText(18, 10, "STAGE CLEAR! Press R to Replay");
        }
    }
}
