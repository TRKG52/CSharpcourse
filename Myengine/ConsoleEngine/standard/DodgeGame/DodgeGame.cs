using ConsoleEngine;

// 게임 v1.0 (태그 game-v1.0.0) — docs/system-plan.md의 규칙 ↔ 구현 대응표를 따른다
class DodgeGame : GameBase
{
    private const int Width = 30;             // 규칙 1: 30×20칸
    private const int Height = 20;
    private const float SpawnInterval = 0.3f; // 규칙 3
    private const float RockSpeed = 10f;
    private const float GoalSeconds = 60f;    // 최종 목표

    // --- [추가] 차징 공격 관련 상수 ---
    private const float MaxChargeTime = 1.0f;    // 완충까지 걸리는 시간 (1초)
    private const float LaserDuration = 0.15f;   // 레이저 이펙트 표시 시간

    private readonly List<Rock> _rocks = new List<Rock>();
    private int _playerX = Width / 2;         // 맨 아래 줄 가운데
    private float _spawnTimer;
    private float _time;
    private GameState _state = GameState.Playing;

    private bool _heavy;
    private bool _wasd;                       // 조작: 화살표 ↔ A/D

    // --- [추가] 차징 공격 상태 변수 ---
    private float _chargeTime = 0f;           // 현재 차징된 시간
    private bool _isCharging = false;         // 차징 중인지 여부
    private float _laserTimer = 0f;           // 레이저 화면 표시 타이머
    private int _laserX = -1;                 // 레이저가 발사된 X 좌표

    public DodgeGame() : base(Width, Height)
    {
        ShowStats = true;
        Keys.Bind(ConsoleKey.LeftArrow, new MoveCommand(this, -1));   // v0.4.0
        Keys.Bind(ConsoleKey.RightArrow, new MoveCommand(this, +1));
    }

    /// <summary>MoveCommand가 부른다. 진행 중일 때만, 화면 안에서만 움직인다.</summary>
    public void MovePlayer(int dx)
    {
        if (_state != GameState.Playing) return;
        int x = _playerX + dx;
        if (x >= 0 && x < Width) _playerX = x;          // 규칙 2
    }

    protected override void Input(ConsoleKey key)    // 묶이지 않은 키만 온다
    {
        if (key == ConsoleKey.Escape) Quit();            // 규칙 6
        if (key == ConsoleKey.K) SwapControls();
    }

    private void SwapControls()
    {
        if (_wasd)
        {
            Keys.Rebind(ConsoleKey.A, ConsoleKey.LeftArrow);
            Keys.Rebind(ConsoleKey.D, ConsoleKey.RightArrow);
        }
        else
        {
            Keys.Rebind(ConsoleKey.LeftArrow, ConsoleKey.A);
            Keys.Rebind(ConsoleKey.RightArrow, ConsoleKey.D);
        }
        _wasd = !_wasd;
    }

    private void Restart()
    {
        _rocks.Clear();
        _playerX = Width / 2;
        _spawnTimer = 0f;
        _time = 0f;
        _state = GameState.Playing;

        // [추가] 재시작 시 차징 상태 초기화
        _chargeTime = 0f;
        _isCharging = false;
        _laserTimer = 0f;
    }

    protected override void Update(float deltaTime)
    {
        if (_state != GameState.Playing)
        {
            if (Keyboard.WasPressed(ConsoleKey.R)) Restart();   // 이번 프레임에 R?
            return;
        }

        if (_heavy) Thread.Sleep(70);

        // [추가] 게임 시간 누적 (기존 코드에 누락되어 있어 클리어 조건을 위해 추가)
        _time += deltaTime;

        if (_time >= GoalSeconds)
        {
            _state = GameState.Clear;
            return;
        }

        // --- [추가] 차징 및 공격 로직 ---
        UpdateChargingAttack(deltaTime);

        _spawnTimer -= deltaTime;
        if (_spawnTimer <= 0f)
        {
            _rocks.Add(new Rock(Random.Shared.Next(Width)));
            _spawnTimer = SpawnInterval;
        }

        for (int i = _rocks.Count - 1; i >= 0; i--)
        {
            Rock rock = _rocks[i];
            rock.Y += RockSpeed * deltaTime;             // 초당 10칸
            if ((int)rock.Y == Height - 1 && rock.X == _playerX)
                _state = GameState.GameOver;              // 규칙 4
            if (rock.Y >= Height) _rocks.RemoveAt(i);
        }
    }

    // --- [추가] 차징 및 공격 처리 메서드 ---
    private void UpdateChargingAttack(float deltaTime)
    {
        // 레이저 이펙트 타이머 감소
        if (_laserTimer > 0f)
        {
            _laserTimer -= deltaTime;
        }

        // 스페이스바를 누르고 있는 동안 (콘솔 키 반복 입력 활용)
        if (Keyboard.WasPressed(ConsoleKey.Spacebar))
        {
            _isCharging = true;
            _chargeTime = Math.Min(_chargeTime + deltaTime, MaxChargeTime);
        }
        // 스페이스바에서 손을 뗐을 때 (이전 프레임까지 차징 중이었으나 이번 프레임에 입력이 없음)
        else if (_isCharging)
        {
            // 완충(1.0초) 되었을 때만 공격 발사!
            if (_chargeTime >= MaxChargeTime)
            {
                FireLaser();
            }

            // 차징 초기화 (완충 전 떼면 캔슬됨)
            _isCharging = false;
            _chargeTime = 0f;
        }
    }

    // --- [추가] 레이저 발사 및 돌 파괴 로직 ---
    private void FireLaser()
    {
        _laserX = _playerX;
        _laserTimer = LaserDuration;

        // 플레이어와 같은 X축에 있는 모든 돌 제거
        for (int i = _rocks.Count - 1; i >= 0; i--)
        {
            if (_rocks[i].X == _playerX)
            {
                _rocks.RemoveAt(i);
            }
        }
    }

    protected override void Render(Screen screen)
    {
        // 기존 UI 겹침 방지를 위해 줄 위치 약간 조정
        screen.DrawText(0, 1, _wasd ? "MOVE A/D (K)" : "MOVE <-/-> (K)");
        screen.DrawText(0, 2, _heavy ? "HEAVY ON (H)" : "H: heavy test");

        // --- [추가] 차징 게이지 UI 표시 ---
        int chargePercent = (int)((_chargeTime / MaxChargeTime) * 100);
        string chargeText = chargePercent >= 100
            ? "CHARGE: [READY!]"
            : $"CHARGE: {chargePercent}%";
        screen.DrawText(0, 3, chargeText);

        // --- [추가] 발사된 레이저 그리기 ---
        if (_laserTimer > 0f)
        {
            for (int y = 0; y < Height - 1; y++)
            {
                screen.Draw(_laserX, y, '|');
            }
        }

        foreach (Rock rock in _rocks)
            screen.Draw(rock.X, (int)rock.Y, '*');

        // 플레이어 그리기 (차징 완료 시 모양 변경으로 시각적 피드백)
        char playerChar = (_isCharging && _chargeTime >= MaxChargeTime) ? 'A' : '@';
        screen.Draw(_playerX, Height - 1, playerChar);

        if (_state == GameState.GameOver)
            screen.DrawText(5, 9, "GAME OVER - R: retry");
        if (_state == GameState.Clear)
            screen.DrawText(6, 9, "CLEAR! - R: retry");
    }
}
