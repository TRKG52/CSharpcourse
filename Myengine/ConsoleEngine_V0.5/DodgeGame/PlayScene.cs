using ConsoleEngine;

// 플레이: 발판을 밟고 점프해서 목표 높이까지 올라가는 플랫폼 게임
class PlayScene : Scene
{
    private const float Gravity = 32f;
    private const float JumpVelocity = -16f;
    private const int GoalHeight = 100;

    private readonly List<Platform> _platforms = new List<Platform>();
    private int _playerX = Arena.Width / 2;
    private float _playerY = Arena.Height - 2;
    private float _velocityY = 0f;
    private bool _isGrounded = true;
    private float _height = 0f;

    public PlayScene()
    {
        Keys.Bind(ConsoleKey.LeftArrow, new MoveCommand(this, -1));
        Keys.Bind(ConsoleKey.RightArrow, new MoveCommand(this, +1));
        Keys.Bind(ConsoleKey.Spacebar, new JumpCommand(this));
        Keys.Bind(ConsoleKey.UpArrow, new JumpCommand(this));

        // 바닥 발판 및 초기 발판 배치
        _platforms.Add(new Platform(0, Arena.Height - 1, Arena.Width));
        for (int y = Arena.Height - 5; y >= 0; y -= 4)
        {
            int width = 6;
            int x = Random.Shared.Next(0, Arena.Width - width + 1);
            _platforms.Add(new Platform(x, y, width));
        }
    }

    public void MovePlayer(int dx)
    {
        int x = _playerX + dx;
        if (x >= 0 && x < Arena.Width) _playerX = x;
    }

    public void JumpPlayer()
    {
        if (_isGrounded)
        {
            _velocityY = JumpVelocity;
            _isGrounded = false;
        }
    }

    public override void Input(ConsoleKey key)
    {
        if (key == ConsoleKey.P) PushScene(new PauseScene());
        if (key == ConsoleKey.Escape) ChangeTo(new TitleScene());
    }

    public override void Update(float deltaTime)
    {
        float prevY = _playerY;
        _velocityY += Gravity * deltaTime;
        _playerY += _velocityY * deltaTime;

        // 화면 절반 이상 올라가면 발판을 아래로 스크롤
        float cameraLine = Arena.Height * 0.45f;
        if (_playerY < cameraLine && _velocityY < 0)
        {
            float diff = cameraLine - _playerY;
            _playerY = cameraLine;
            _height += diff;

            foreach (var p in _platforms)
                p.Y += diff;

            // 화면 아래로 벗어난 발판 제거
            for (int i = _platforms.Count - 1; i >= 0; i--)
            {
                if (_platforms[i].Y >= Arena.Height)
                    _platforms.RemoveAt(i);
            }

            // 위쪽에 새 발판 생성
            float minY = Arena.Height;
            foreach (var p in _platforms)
                if (p.Y < minY) minY = p.Y;

            while (minY > 4f)
            {
                minY -= 4f;
                int width = Random.Shared.Next(5, 8);
                int x = Random.Shared.Next(0, Arena.Width - width + 1);
                _platforms.Add(new Platform(x, minY, width));
            }
        }

        // 목표 높이 도달 시 클리어
        if ((int)_height >= GoalHeight)
        {
            ChangeTo(new ResultScene(true, (int)_height));
            return;
        }

        // 낙하 중 발판 착지 판정
        _isGrounded = false;
        if (_velocityY >= 0)
        {
            foreach (var p in _platforms)
            {
                if (_playerX >= p.X && _playerX < p.X + p.Width)
                {
                    if (prevY <= p.Y - 1f + 0.2f && _playerY >= p.Y - 1f)
                    {
                        _playerY = p.Y - 1f;
                        _velocityY = 0f;
                        _isGrounded = true;
                        break;
                    }
                }
            }
        }

        // 화면 아래로 추락 시 게임 오버
        if (_playerY >= Arena.Height)
        {
            ChangeTo(new ResultScene(false, (int)_height));
        }
    }

    public override void Render(Screen screen)
    {
        foreach (var p in _platforms)
        {
            int py = (int)p.Y;
            if (py >= 0 && py < Arena.Height)
            {
                screen.DrawText(p.X, py, new string('=', p.Width));
            }
        }

        int drawY = (int)_playerY;
        if (drawY >= 0 && drawY < Arena.Height)
            screen.Draw(_playerX, drawY, '@');

        screen.DrawText(0, 0, $"HEIGHT {(int)_height}/{GoalHeight}m");
        screen.DrawText(0, 1, "SPACE: jump  P: pause");
    }
}
