namespace ConsoleEngine;

public class PlatformerGame : GameBase
{
    private const int ScreenWidth = 45;
    private const int ScreenHeight = 24;
    private const float ScrollThresholdY = 9f;

    private Player _player = null!;
    private readonly List<Platform> _platforms = new List<Platform>();
    private readonly List<Enemy> _enemies = new List<Enemy>();
    private float _highestPlatformY;
    private float _climbedHeight;
    private int _bonusScore;
    private bool _isGameOver;

    public PlatformerGame() : base(ScreenWidth, ScreenHeight, 20)
    {
        ShowStats = true;
        InitLevel();
    }

    private void InitLevel()
    {
        _platforms.Clear();
        _enemies.Clear();
        _climbedHeight = 0f;
        _bonusScore = 0;
        _isGameOver = false;

        // 시작 바닥 및 초기 발판 생성
        _platforms.Add(new Platform(0f, ScreenHeight - 2f, ScreenWidth, 2f, PlatformType.Normal));
        _player = new Player(ScreenWidth / 2f, ScreenHeight - 4f, ScreenWidth, ScreenHeight);

        _highestPlatformY = ScreenHeight - 2f;
        while (_highestPlatformY > -5f)
        {
            SpawnNextPlatform();
        }
    }

    private void SpawnNextPlatform()
    {
        float gapY = Random.Shared.Next(3, 5); // 점프로 도달 가능한 세로 간격 (3~4칸)
        float nextY = _highestPlatformY - gapY;
        float width = Random.Shared.Next(6, 11);
        float x = Random.Shared.Next(1, ScreenWidth - (int)width - 1);

        // 15% 확률로 높이 튀어오르는 스프링 발판(^) 생성
        PlatformType type = Random.Shared.NextDouble() < 0.15 ? PlatformType.Spring : PlatformType.OneWay;
        _platforms.Add(new Platform(x, nextY, width, 1f, type));

        // 일정 높이 이상부터 20% 확률로 발판 위 순찰 적 배치
        if (_climbedHeight > 15f && width >= 7f && Random.Shared.NextDouble() < 0.2)
        {
            _enemies.Add(new Enemy(x, nextY - 1f, width - 1f));
        }

        _highestPlatformY = nextY;
    }

    protected override void Input(ConsoleKey key)
    {
        if (key == ConsoleKey.Escape) Quit();
    }

    protected override void Update(float deltaTime)
    {
        if (_isGameOver)
        {
            if (Keyboard.WasPressed(ConsoleKey.R)) InitLevel();
            return;
        }

        _player.HandleInput(Keyboard);
        _player.UpdateWithWorld(deltaTime, _platforms, _enemies);

        // 플레이어가 화면 상단 기준선 위로 올라가면 카메라 스크롤 (월드 전체를 아래로 내림)
        if (_player.Y < ScrollThresholdY)
        {
            float shiftY = ScrollThresholdY - _player.Y;
            _player.Y = ScrollThresholdY;
            _climbedHeight += shiftY;
            _highestPlatformY += shiftY;

            foreach (var p in _platforms) p.Y += shiftY;
            foreach (var e in _enemies) e.Y += shiftY;
        }

        // 위쪽 화면 밖에 새 발판 계속 생성
        while (_highestPlatformY > -4f)
        {
            SpawnNextPlatform();
        }

        // 화면 아래로 벗어난 발판 및 적 정리
        _platforms.RemoveAll(p => p.Y > ScreenHeight + 2f);
        _enemies.RemoveAll(e => !e.IsActive || e.Y > ScreenHeight + 2f);

        foreach (var enemy in _enemies)
        {
            bool wasAlive = enemy.IsAlive;
            enemy.Update(deltaTime);
            if (wasAlive && !enemy.IsAlive)
            {
                _bonusScore += 100;
            }
        }

        if (!_player.IsAlive)
        {
            _isGameOver = true;
        }
    }

    protected override void Render(Screen screen)
    {
        foreach (var platform in _platforms)
            platform.Render(screen);

        foreach (var enemy in _enemies)
            enemy.Render(screen);

        _player.Render(screen);

        int totalScore = (int)(_climbedHeight * 10f) + _bonusScore;
        screen.DrawText(0, 0, $"HP:{_player.Hp} SCORE:{totalScore}");

        if (_isGameOver)
        {
            screen.DrawText(9, 10, "GAME OVER! Press R to Retry");
            screen.DrawText(12, 12, $"FINAL SCORE: {totalScore}");
        }
    }
}
