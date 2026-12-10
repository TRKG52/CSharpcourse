using System.Text;
using System.Text.Json;

namespace NeonSurvivorShooter;

public class Program
{
    private static GameData _data = new();
    private static ConsoleDoubleBuffer _buffer = null!;
    private static readonly Random _rng = new();

    private static bool _running = true;
    private static bool _paused = false;
    private static bool _shopOpen = false;
    private static bool _gameOver = false;
    private static bool _debugCollision = false;

    private static int _stage;
    private static int _stageKills;
    private static int _stageTargetKills;
    private static int _totalKills;
    private static int _gold;
    private static int _spawnTimer;
    private static int _bannerTimer;
    private static string _bannerText = "";
    private static int _shakeTime;
    private static int _shopCursor;

    private static double _playerX;
    private static double _playerY;
    private static double _playerRadius;
    private static double _playerSpeed;
    private static double _playerHp;
    private static double _playerMaxHp;
    private static int _playerFireRate;
    private static int _playerFireCooldown;
    private static int _playerDamage;
    private static double _playerBulletSpeed;
    private static int _playerMultishot;
    private static double _playerMagnetRange;
    private static double _playerExplosionRadius;

    private static readonly List<Bullet> _bullets = [];
    private static readonly List<Enemy> _enemies = [];
    private static readonly List<Gem> _gems = [];
    private static readonly List<Particle> _particles = [];
    private static readonly List<FloatingText> _floatingTexts = [];

    private const double WorldScale = 0.08;

    private static double Distance(double dx, double dy) => Math.Sqrt(dx * dx + dy * dy);

    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.CursorVisible = false;

        LoadGameData();

        int initW = Math.Clamp(Console.WindowWidth, 80, 140);
        int initH = Math.Clamp(Console.WindowHeight, 28, 45);
        _buffer = new ConsoleDoubleBuffer(initW, initH);

        ResetGame();

        const int targetFps = 30;
        const int frameMs = 1000 / targetFps;

        while (_running)
        {
            long frameStart = Environment.TickCount64;

            HandleResize();
            ProcessInput();

            if (!_paused && !_shopOpen && !_gameOver)
            {
                UpdateGame();
            }

            RenderScene();
            _buffer.Present();

            int elapsed = (int)(Environment.TickCount64 - frameStart);
            int sleep = frameMs - elapsed;
            if (sleep > 0)
            {
                Thread.Sleep(sleep);
            }
        }

        Console.ResetColor();
        Console.Clear();
        Console.CursorVisible = true;
    }

    private static void LoadGameData()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "data.json");
        if (!File.Exists(path))
        {
            path = "data.json";
        }

        if (File.Exists(path))
        {
            string json = File.ReadAllText(path, Encoding.UTF8);
            _data = JsonSerializer.Deserialize<GameData>(json) ?? new GameData();
        }
    }

    private static void ResetGame()
    {
        _paused = false;
        _shopOpen = false;
        _gameOver = false;
        _shopCursor = 0;

        _stage = _data.InitialState.Stage;
        _stageKills = _data.InitialState.StageKills;
        _stageTargetKills = _data.InitialState.StageTargetKills;
        _totalKills = _data.InitialState.TotalKills;
        _gold = _data.InitialState.Gold;
        _bannerTimer = 60;
        _bannerText = _data.InitialState.BannerText;

        _playerX = _buffer.LogicalWidth / 2.0;
        _playerY = _buffer.LogicalHeight / 2.0;
        _playerRadius = Math.Max(0.8, _data.PlayerDefaults.Radius * WorldScale);
        _playerSpeed = _data.PlayerDefaults.Speed * 0.22;
        _playerHp = _data.PlayerDefaults.Hp;
        _playerMaxHp = _data.PlayerDefaults.MaxHp;
        _playerFireRate = Math.Max(4, _data.PlayerDefaults.FireRate / 2);
        _playerFireCooldown = 0;
        _playerDamage = _data.PlayerDefaults.Damage;
        _playerBulletSpeed = _data.PlayerDefaults.BulletSpeed * 0.28;
        _playerMultishot = _data.PlayerDefaults.Multishot;
        _playerMagnetRange = _data.PlayerDefaults.ResetMagnetRange * WorldScale;
        _playerExplosionRadius = _data.PlayerDefaults.ExplosionRadius * WorldScale;

        foreach (var upg in _data.Upgrades)
        {
            upg.CurrentLevel = upg.IsConsumable ? 0 : upg.InitialLevel;
        }

        _bullets.Clear();
        _enemies.Clear();
        _gems.Clear();
        _particles.Clear();
        _floatingTexts.Clear();
    }

    private static void HandleResize()
    {
        int w = Math.Clamp(Console.WindowWidth, 60, 180);
        int h = Math.Clamp(Console.WindowHeight, 22, 60);
        if (w != _buffer.Width || h != _buffer.Height)
        {
            _buffer.Resize(w, h);
        }
    }

    private static void ProcessInput()
    {
        double moveX = 0;
        double moveY = 0;

        while (Console.KeyAvailable)
        {
            var keyInfo = Console.ReadKey(intercept: true);
            var key = keyInfo.Key;

            if (key == ConsoleKey.Escape)
            {
                if (_shopOpen) _shopOpen = false;
                else _running = false;
                return;
            }

            if (key == ConsoleKey.F2)
            {
                _debugCollision = !_debugCollision;
            }

            if (_gameOver)
            {
                if (key == ConsoleKey.R || key == ConsoleKey.Enter)
                {
                    ResetGame();
                }
                continue;
            }

            if (key == ConsoleKey.B)
            {
                _shopOpen = !_shopOpen;
                continue;
            }

            if (key == ConsoleKey.P && !_shopOpen)
            {
                _paused = !_paused;
                continue;
            }

            if (_shopOpen)
            {
                if (key == ConsoleKey.UpArrow || key == ConsoleKey.W)
                {
                    _shopCursor = (_shopCursor - 1 + _data.Upgrades.Count) % _data.Upgrades.Count;
                }
                else if (key == ConsoleKey.DownArrow || key == ConsoleKey.S)
                {
                    _shopCursor = (_shopCursor + 1) % _data.Upgrades.Count;
                }
                else if (key == ConsoleKey.Enter || key == ConsoleKey.Spacebar)
                {
                    TryBuyUpgrade(_data.Upgrades[_shopCursor]);
                }
                continue;
            }

            if (key == ConsoleKey.W || key == ConsoleKey.UpArrow) moveY -= 1;
            if (key == ConsoleKey.S || key == ConsoleKey.DownArrow) moveY += 1;
            if (key == ConsoleKey.A || key == ConsoleKey.LeftArrow) moveX -= 1;
            if (key == ConsoleKey.D || key == ConsoleKey.RightArrow) moveX += 1;
        }

        if (!_paused && !_shopOpen && !_gameOver && (moveX != 0 || moveY != 0))
        {
            double len = Math.Sqrt(moveX * moveX + moveY * moveY);
            _playerX += (moveX / len) * _playerSpeed * 2.2;
            _playerY += (moveY / len) * _playerSpeed * 2.2;

            _playerX = Math.Clamp(_playerX, 1.5, _buffer.LogicalWidth - 2.0);
            _playerY = Math.Clamp(_playerY, 3.0, _buffer.LogicalHeight - 2.5);
        }
    }

    private static void TryBuyUpgrade(UpgradeConfig upg)
    {
        int cost = upg.GetCost();
        bool isMax = !upg.IsConsumable && upg.CurrentLevel >= upg.MaxLevel;
        if (isMax || _gold < cost) return;

        _gold -= cost;
        upg.CurrentLevel++;

        switch (upg.Effect.Stat)
        {
            case "damage":
                _playerDamage += (int)upg.Effect.Value;
                break;
            case "fireRate":
                _playerFireRate = Math.Max(3, (int)Math.Floor(_playerFireRate * upg.Effect.Value));
                break;
            case "multishot":
                _playerMultishot += (int)upg.Effect.Value;
                break;
            case "speed":
                _playerSpeed += upg.Effect.Value * 0.22;
                break;
            case "maxHp":
                _playerMaxHp += upg.Effect.Value;
                _playerHp = Math.Min(_playerMaxHp, _playerHp + upg.Effect.Heal);
                break;
            case "magnetRange":
                _playerMagnetRange += upg.Effect.Value * WorldScale;
                break;
            case "explosionRadius":
                _playerExplosionRadius += upg.Effect.Value * WorldScale;
                break;
            case "hp":
                _playerHp = Math.Min(_playerMaxHp, _playerHp + Math.Ceiling(_playerMaxHp * upg.Effect.Value));
                break;
        }
    }

    private static void UpdateGame()
    {
        if (_bannerTimer > 0) _bannerTimer--;
        if (_shakeTime > 0) _shakeTime--;

        if (_playerFireCooldown > 0) _playerFireCooldown--;
        if (_playerFireCooldown <= 0 && _enemies.Count > 0)
        {
            ShootNearestEnemy();
            _playerFireCooldown = _playerFireRate;
        }

        UpdateSpawning();

        for (int i = _bullets.Count - 1; i >= 0; i--)
        {
            var b = _bullets[i];
            b.X += b.Vx;
            b.Y += b.Vy;
            b.Life--;

            if (b.Life <= 0 || b.X < -2 || b.X > _buffer.LogicalWidth + 2 || b.Y < 1 || b.Y > _buffer.LogicalHeight + 2)
            {
                _bullets.RemoveAt(i);
            }
        }

        UpdateEnemiesAndCollisions();
        UpdateGems();
        UpdateEffects();
    }

    private static void ShootNearestEnemy()
    {
        Enemy nearest = _enemies[0];
        double minDist = double.MaxValue;

        foreach (var e in _enemies)
        {
            double d = Distance(e.X - _playerX, e.Y - _playerY);
            if (d < minDist)
            {
                minDist = d;
                nearest = e;
            }
        }

        double baseAngle = Math.Atan2(nearest.Y - _playerY, nearest.X - _playerX);
        double spread = _data.BulletDefaults.SpreadAngle;

        for (int i = 0; i < _playerMultishot; i++)
        {
            double offset = (i - (_playerMultishot - 1) / 2.0) * spread;
            double angle = baseAngle + offset;

            _bullets.Add(new Bullet
            {
                X = _playerX + Math.Cos(angle) * (_playerRadius + 0.5),
                Y = _playerY + Math.Sin(angle) * (_playerRadius + 0.5),
                Vx = Math.Cos(angle) * _playerBulletSpeed,
                Vy = Math.Sin(angle) * _playerBulletSpeed,
                Radius = Math.Max(0.4, _data.BulletDefaults.Radius * WorldScale),
                Damage = _playerDamage,
                Life = _data.BulletDefaults.Life
            });
        }
    }

    private static void UpdateSpawning()
    {
        int spawnInterval = Math.Max(8, (int)Math.Floor((68 - (_stage - 1) * 5.5) / 2.0));
        int batchCount = 1 + (_stage - 1) / 2;
        int maxActiveEnemies = 25 + _stage * 12;

        _spawnTimer++;
        if (_spawnTimer >= spawnInterval)
        {
            _spawnTimer = 0;
            for (int i = 0; i < batchCount; i++)
            {
                if (_enemies.Count < maxActiveEnemies)
                {
                    SpawnEnemySingle();
                }
            }
        }
    }

    private static void SpawnEnemySingle()
    {
        double w = _buffer.LogicalWidth;
        double h = _buffer.LogicalHeight;
        int side = _rng.Next(4);
        double x, y;

        if (side == 0) { x = _rng.NextDouble() * w; y = 2.0; }
        else if (side == 1) { x = w - 1.5; y = 2.0 + _rng.NextDouble() * (h - 3.0); }
        else if (side == 2) { x = _rng.NextDouble() * w; y = h - 1.5; }
        else { x = 1.0; y = 2.0 + _rng.NextDouble() * (h - 3.0); }

        double stageScale = 1.0 + (_stage - 1) * 0.22;
        double roll = _rng.NextDouble();

        EnemyConfig cfg = _data.Enemies.First(e => e.Type == "standard");
        var tank = _data.Enemies.FirstOrDefault(e => e.Type == "tank");
        var fast = _data.Enemies.FirstOrDefault(e => e.Type == "fast");

        if (tank != null && _stage >= tank.MinStage && roll < tank.SpawnThreshold)
            cfg = tank;
        else if (fast != null && _stage >= fast.MinStage && roll < fast.SpawnThreshold)
            cfg = fast;

        double rawSpeed = cfg.BaseSpeedMin + _rng.NextDouble() * (cfg.BaseSpeedMax - cfg.BaseSpeedMin);
        double speed = rawSpeed * (1.0 + (_stage - 1) * cfg.StageSpeedScale) * 0.14;

        _enemies.Add(new Enemy
        {
            Type = cfg.Type,
            X = x,
            Y = y,
            Radius = Math.Max(0.7, cfg.Radius * WorldScale),
            Speed = speed,
            Hp = Math.Round(cfg.BaseHp * stageScale),
            MaxHp = Math.Round(cfg.BaseHp * stageScale),
            Damage = cfg.BaseDamage + _stage * cfg.StageDamageStep,
            Gold = cfg.BaseGold + _stage * cfg.StageGoldStep
        });
    }

    private static void UpdateEnemiesAndCollisions()
    {
        for (int i = _enemies.Count - 1; i >= 0; i--)
        {
            var e = _enemies[i];
            double angle = Math.Atan2(_playerY - e.Y, _playerX - e.X);
            e.X += Math.Cos(angle) * e.Speed;
            e.Y += Math.Sin(angle) * e.Speed;

            bool killed = false;
            for (int j = _bullets.Count - 1; j >= 0; j--)
            {
                var b = _bullets[j];
                double dist = Distance(e.X - b.X, e.Y - b.Y);
                if (dist < e.Radius + b.Radius)
                {
                    e.Hp -= b.Damage;

                    if (_playerExplosionRadius > 0)
                    {
                        SpawnParticles(b.X, b.Y, ConsoleColor.DarkYellow, 5);
                        int splashDamage = (int)Math.Ceiling(b.Damage * 0.5);
                        for (int k = _enemies.Count - 1; k >= 0; k--)
                        {
                            if (k == i) continue;
                            var other = _enemies[k];
                            if (Distance(other.X - b.X, other.Y - b.Y) <= _playerExplosionRadius + other.Radius)
                            {
                                other.Hp -= splashDamage;
                                AddFloatingText(other.X, other.Y - 1, $"-{splashDamage}", ConsoleColor.DarkYellow);
                            }
                        }
                    }

                    _bullets.RemoveAt(j);
                    SpawnParticles(b.X, b.Y, ConsoleColor.Cyan, 3);
                    AddFloatingText(e.X, e.Y - 1, $"-{b.Damage}", ConsoleColor.Cyan);

                    if (e.Hp <= 0)
                    {
                        killed = true;
                        break;
                    }
                }
            }

            if (killed || e.Hp <= 0)
            {
                SpawnParticles(e.X, e.Y, ConsoleColor.Red, 7);
                _shakeTime = Math.Max(_shakeTime, 3);

                _gems.Add(new Gem
                {
                    X = e.X,
                    Y = e.Y,
                    Value = e.Gold,
                    Radius = 0.6
                });

                _enemies.RemoveAt(i);
                _totalKills++;
                _stageKills++;

                if (_stageKills >= _stageTargetKills)
                {
                    AdvanceStage();
                }
                continue;
            }

            double pDist = Distance(e.X - _playerX, e.Y - _playerY);
            if (pDist < e.Radius + _playerRadius)
            {
                _playerHp -= e.Damage * 0.12;
                _shakeTime = Math.Max(_shakeTime, 2);
                if (_playerHp <= 0)
                {
                    _playerHp = 0;
                    _gameOver = true;
                    return;
                }
            }
        }
    }

    private static void AdvanceStage()
    {
        _stage++;
        _stageKills = 0;
        _stageTargetKills = (int)Math.Round(15 + (_stage - 1) * 8.0);
        int clearBonus = 30 + _stage * 15;
        _gold += clearBonus;
        _bannerTimer = 75;
        _bannerText = $"STAGE {_stage} · 적 출현량 증가! (+{clearBonus} CR)";
        _shakeTime = 6;
    }

    private static void UpdateGems()
    {
        for (int i = _gems.Count - 1; i >= 0; i--)
        {
            var g = _gems[i];
            double dist = Distance(_playerX - g.X, _playerY - g.Y);
            if (dist < _playerMagnetRange)
            {
                double angle = Math.Atan2(_playerY - g.Y, _playerX - g.X);
                g.X += Math.Cos(angle) * 0.65;
                g.Y += Math.Sin(angle) * 0.65;
            }

            if (dist < _playerRadius + g.Radius + 0.5)
            {
                _gold += g.Value;
                AddFloatingText(_playerX, _playerY - 1.5, $"+{g.Value} CR", ConsoleColor.Yellow);
                _gems.RemoveAt(i);
            }
        }
    }

    private static void UpdateEffects()
    {
        for (int i = _particles.Count - 1; i >= 0; i--)
        {
            var p = _particles[i];
            p.X += p.Vx;
            p.Y += p.Vy;
            p.Vx *= 0.9;
            p.Vy *= 0.9;
            p.Life--;
            if (p.Life <= 0) _particles.RemoveAt(i);
        }

        for (int i = _floatingTexts.Count - 1; i >= 0; i--)
        {
            var ft = _floatingTexts[i];
            ft.Y -= 0.12;
            ft.Life--;
            if (ft.Life <= 0) _floatingTexts.RemoveAt(i);
        }
    }

    private static void SpawnParticles(double x, double y, ConsoleColor color, int count)
    {
        char[] glyphs = ['*', '+', '.', 'x'];
        for (int i = 0; i < count; i++)
        {
            double angle = _rng.NextDouble() * Math.PI * 2;
            double spd = 0.15 + _rng.NextDouble() * 0.45;
            _particles.Add(new Particle
            {
                X = x,
                Y = y,
                Vx = Math.Cos(angle) * spd,
                Vy = Math.Sin(angle) * spd,
                Life = 8 + _rng.Next(8),
                Glyph = glyphs[_rng.Next(glyphs.Length)],
                Color = color
            });
        }
    }

    private static void AddFloatingText(double x, double y, string text, ConsoleColor color)
    {
        _floatingTexts.Add(new FloatingText
        {
            X = x,
            Y = y,
            Text = text,
            Color = color,
            Life = 18
        });
    }

    private static void RenderScene()
    {
        _buffer.ClearBackBuffer(ConsoleColor.Black);

        int shakeX = _shakeTime > 0 ? _rng.Next(-1, 2) : 0;
        int shakeY = _shakeTime > 0 ? _rng.Next(-1, 2) : 0;

        for (int y = 3; y < _buffer.Height - 1; y += 4)
        {
            for (int x = 2; x < _buffer.Width - 2; x += 8)
            {
                _buffer.SetRawCell(x + shakeX, y + shakeY, '+', ConsoleColor.DarkBlue);
            }
        }

        for (int x = 0; x < _buffer.Width; x++)
        {
            _buffer.SetRawCell(x, 2, '=', ConsoleColor.DarkCyan);
            _buffer.SetRawCell(x, _buffer.Height - 1, '=', ConsoleColor.DarkCyan);
        }

        foreach (var g in _gems)
        {
            _buffer.DrawLogicalPoint(g.X, g.Y, "<>", ConsoleColor.Yellow);
        }

        foreach (var b in _bullets)
        {
            _buffer.DrawLogicalPoint(b.X, b.Y, "()", ConsoleColor.Cyan);
        }

        foreach (var e in _enemies)
        {
            ConsoleColor eColor = e.Type switch
            {
                "tank" => ConsoleColor.DarkYellow,
                "fast" => ConsoleColor.Magenta,
                _ => ConsoleColor.Red
            };

            if (e.Type == "tank")
            {
                _buffer.DrawLogicalCircle(e.X, e.Y, e.Radius, '#', eColor, filled: true);
            }
            else if (e.Type == "fast")
            {
                _buffer.DrawLogicalPoint(e.X, e.Y, "><", eColor);
            }
            else
            {
                _buffer.DrawLogicalCircle(e.X, e.Y, e.Radius, '@', eColor, filled: true);
            }

            if (e.Hp < e.MaxHp)
            {
                int rx = (int)Math.Round(e.X * 2.0) - 2;
                int ry = (int)Math.Round(e.Y - e.Radius) - 1;
                int filled = Math.Max(0, (int)Math.Round((e.Hp / e.MaxHp) * 4));
                string bar = new string('=', filled) + new string('-', 4 - filled);
                _buffer.DrawText(rx, ry, bar, ConsoleColor.Red);
            }

            if (_debugCollision)
            {
                _buffer.DrawLogicalCircle(e.X, e.Y, e.Radius, '.', ConsoleColor.Green, filled: false);
            }
        }

        _buffer.DrawLogicalCircle(_playerX, _playerY, _playerRadius, 'O', ConsoleColor.Cyan, filled: true);
        _buffer.DrawLogicalPoint(_playerX, _playerY, "[]", ConsoleColor.White, ConsoleColor.DarkCyan);

        if (_debugCollision)
        {
            _buffer.DrawLogicalCircle(_playerX, _playerY, _playerMagnetRange, '.', ConsoleColor.DarkGray, filled: false);
        }

        foreach (var p in _particles)
        {
            _buffer.SetRawCell((int)Math.Round(p.X * 2.0), (int)Math.Round(p.Y), p.Glyph, p.Color);
        }

        foreach (var ft in _floatingTexts)
        {
            int tx = (int)Math.Round(ft.X * 2.0) - ft.Text.Length / 2;
            int ty = (int)Math.Round(ft.Y);
            _buffer.DrawText(tx, ty, ft.Text, ft.Color);
        }

        RenderHUD();

        if (_bannerTimer > 0 && !_shopOpen && !_gameOver)
        {
            int bx = Math.Max(1, (_buffer.Width - _bannerText.Length) / 2);
            _buffer.DrawText(bx, 5, _bannerText, ConsoleColor.Cyan);
        }

        if (_shopOpen) RenderShopModal();
        else if (_paused) RenderPauseModal();
        else if (_gameOver) RenderGameOverModal();
    }

    private static void RenderHUD()
    {
        string leftHud = $" STAGE {_stage} | GOLD: {_gold} CR | KILLS: {_totalKills} ({_stageKills}/{_stageTargetKills}) ";
        _buffer.DrawText(1, 0, leftHud, ConsoleColor.Cyan);

        string controlsHint = "[WASD/방향키] 이동  [B] 상점  [P] 일시정지  [ESC] 종료";
        int hintX = Math.Max(1, _buffer.Width - controlsHint.Length - 1);
        _buffer.DrawText(hintX, 0, controlsHint, ConsoleColor.Gray);

        int barLen = 20;
        int filled = (int)Math.Clamp(Math.Round((_playerHp / _playerMaxHp) * barLen), 0, barLen);
        string hpBar = $" HP [{new string('#', filled)}{new string('-', barLen - filled)}] {(int)Math.Ceiling(_playerHp)}/{(int)_playerMaxHp} ";
        ConsoleColor hpColor = (_playerHp / _playerMaxHp) > 0.35 ? ConsoleColor.Green : ConsoleColor.Red;
        _buffer.DrawText(1, 1, hpBar, hpColor);

        string ratioInfo = $"Aspect 2:1 Corrected ({_buffer.Width}x{_buffer.Height} -> {_buffer.LogicalWidth:F0}x{_buffer.LogicalHeight:F0})";
        _buffer.DrawText(Math.Max(1, _buffer.Width - ratioInfo.Length - 1), 1, ratioInfo, ConsoleColor.DarkGray);
    }

    private static void RenderShopModal()
    {
        int boxW = Math.Min(74, _buffer.Width - 4);
        int boxH = Math.Min(_data.Upgrades.Count + 7, _buffer.Height - 4);
        int startX = (_buffer.Width - boxW) / 2;
        int startY = (_buffer.Height - boxH) / 2;

        _buffer.DrawBox(startX, startY, boxW, boxH, ConsoleColor.Cyan, ConsoleColor.DarkBlue);
        _buffer.DrawText(startX + 2, startY + 1, $"=== UPGRADE SHOP ===   보유 크레딧: {_gold} CR", ConsoleColor.Yellow, ConsoleColor.DarkBlue);

        for (int i = 0; i < _data.Upgrades.Count; i++)
        {
            if (startY + 3 + i >= startY + boxH - 2) break;
            var upg = _data.Upgrades[i];
            int cost = upg.GetCost();
            bool isMax = !upg.IsConsumable && upg.CurrentLevel >= upg.MaxLevel;
            bool selected = i == _shopCursor;

            string lvText = upg.IsConsumable ? "[소모품]" : $"[Lv.{upg.CurrentLevel}/{upg.MaxLevel}]";
            string priceText = isMax ? "MAX" : $"{cost} CR";
            string prefix = selected ? "> " : "  ";
            string line = $"{prefix}{upg.Name} {lvText} - {priceText}";

            ConsoleColor fg = selected ? ConsoleColor.Black : (isMax || _gold < cost ? ConsoleColor.DarkGray : ConsoleColor.White);
            ConsoleColor bg = selected ? ConsoleColor.Cyan : ConsoleColor.DarkBlue;

            _buffer.DrawText(startX + 2, startY + 3 + i, line.PadRight(boxW - 4), fg, bg);
        }

        var currentUpg = _data.Upgrades[_shopCursor];
        _buffer.DrawText(startX + 2, startY + boxH - 2, $"설명: {currentUpg.Desc}  ([Enter] 구매 / [B/ESC] 닫기)", ConsoleColor.Green, ConsoleColor.DarkBlue);
    }

    private static void RenderPauseModal()
    {
        int boxW = 42;
        int boxH = 7;
        int startX = (_buffer.Width - boxW) / 2;
        int startY = (_buffer.Height - boxH) / 2;

        _buffer.DrawBox(startX, startY, boxW, boxH, ConsoleColor.Yellow, ConsoleColor.DarkBlue);
        _buffer.DrawText(startX + 16, startY + 2, "PAUSED", ConsoleColor.Yellow, ConsoleColor.DarkBlue);
        _buffer.DrawText(startX + 6, startY + 4, "계속하려면 [P] 키를 누르세요.", ConsoleColor.White, ConsoleColor.DarkBlue);
    }

    private static void RenderGameOverModal()
    {
        int boxW = 48;
        int boxH = 9;
        int startX = (_buffer.Width - boxW) / 2;
        int startY = (_buffer.Height - boxH) / 2;

        _buffer.DrawBox(startX, startY, boxW, boxH, ConsoleColor.Red, ConsoleColor.DarkRed);
        _buffer.DrawText(startX + 16, startY + 2, "SYSTEM OFFLINE", ConsoleColor.White, ConsoleColor.DarkRed);
        _buffer.DrawText(startX + 8, startY + 4, $"도달 스테이지: {_stage}  |  총 처치: {_totalKills}", ConsoleColor.Yellow, ConsoleColor.DarkRed);
        _buffer.DrawText(startX + 7, startY + 6, "다시 시작하려면 [R] 키를 누르세요.", ConsoleColor.Cyan, ConsoleColor.DarkRed);
    }
}
