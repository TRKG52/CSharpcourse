using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace ConsolePlatformerBoshy
{
    // ==========================================
    // 1. 엔진 코어: DeltaTime 및 3단계 입력 처리
    // ==========================================
    public static class Time
    {
        public static float DeltaTime { get; private set; }
        private static readonly Stopwatch _sw = Stopwatch.StartNew();
        private static double _lastTime = 0;

        public static void Update()
        {
            double current = _sw.Elapsed.TotalSeconds;
            DeltaTime = (float)(current - _lastTime);
            if (DeltaTime > 0.1f) DeltaTime = 0.1f;
            _lastTime = current;
        }
    }

    public static class Input
    {
        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int vKey);

        private static readonly bool[] _prev = new bool[256];
        private static readonly bool[] _curr = new bool[256];

        public static void Update()
        {
            for (int i = 0; i < 256; i++)
            {
                _prev[i] = _curr[i];
                if (OperatingSystem.IsWindows())
                    _curr[i] = (GetAsyncKeyState(i) & 0x8000) != 0;
            }
        }

        public static bool GetKeyDown(ConsoleKey key) => _curr[(int)key] && !_prev[(int)key]; // 눌렀을 때
        public static bool GetKey(ConsoleKey key) => _curr[(int)key];                        // 누르고 있을 때
        public static bool GetKeyUp(ConsoleKey key) => !_curr[(int)key] && _prev[(int)key];  // 뗐을 때
    }

    // ==========================================
    // 2. 렌더러: 더블 버퍼링 (화면 깜빡임 방지)
    // ==========================================
    public class Renderer
    {
        public int Width { get; }
        public int Height { get; }
        private readonly char[,] _buffer;

        public Renderer(int width, int height)
        {
            Width = width;
            Height = height;
            _buffer = new char[height, width];
            Console.CursorVisible = false;
            if (OperatingSystem.IsWindows())
            {
                try
                {
                    Console.SetWindowSize(Math.Min(width, Console.LargestWindowWidth), Math.Min(height + 1, Console.LargestWindowHeight));
                    Console.SetBufferSize(width, height + 1);
                }
                catch { }
            }
        }

        public void Clear()
        {
            for (int y = 0; y < Height; y++)
                for (int x = 0; x < Width; x++)
                    _buffer[y, x] = ' ';
        }

        public void DrawText(int x, int y, string text)
        {
            if (y < 0 || y >= Height) return;
            for (int i = 0; i < text.Length; i++)
            {
                int px = x + i;
                if (px >= 0 && px < Width) _buffer[y, px] = text[i];
            }
        }

        public void DrawSprite(int x, int y, string[] sprite)
        {
            for (int row = 0; row < sprite.Length; row++)
                DrawText(x, y + row, sprite[row]);
        }

        public void Present()
        {
            Console.SetCursorPosition(0, 0);
            StringBuilder sb = new StringBuilder(Width * Height + Height);
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++) sb.Append(_buffer[y, x]);
                if (y < Height - 1) sb.AppendLine();
            }
            Console.Write(sb.ToString());
        }
    }

    // ==========================================
    // 3. 컴포넌트 시스템: 스프라이트, 애니메이션, 충돌
    // ==========================================
    public abstract class Component
    {
        public GameObject Owner { get; set; } = null!;
        public virtual void Update() { }
        public virtual void Render(Renderer renderer) { }
    }

    public class GameObject
    {
        public string Tag { get; set; } = "Default";
        public float X { get; set; }
        public float Y { get; set; }
        public float VelX { get; set; }
        public float VelY { get; set; }
        public float Timer { get; set; }
        public float BaseX { get; set; }
        public bool IsActive { get; set; } = true;
        private readonly List<Component> _components = new();

        public T AddComponent<T>(T comp) where T : Component
        {
            comp.Owner = this;
            _components.Add(comp);
            return comp;
        }

        public T? GetComponent<T>() where T : Component
        {
            foreach (var c in _components)
                if (c is T target) return target;
            return null;
        }

        public void Update() { foreach (var c in _components) c.Update(); }
        public void Render(Renderer r) { foreach (var c in _components) c.Render(r); }
    }

    public class SpriteAnimator : Component
    {
        private readonly Dictionary<string, List<string[]>> _animations = new();
        private string _currentAnim = "";
        private int _frameIndex = 0;
        private float _timer = 0f;
        public float FrameDuration { get; set; } = 0.15f;

        public string[] CurrentSprite =>
            _animations.ContainsKey(_currentAnim) ? _animations[_currentAnim][_frameIndex] : Array.Empty<string>();

        public int Width => CurrentSprite.Length > 0 ? CurrentSprite[0].Length : 0;
        public int Height => CurrentSprite.Length;

        public void AddAnimation(string name, List<string[]> frames)
        {
            _animations[name] = frames;
            if (string.IsNullOrEmpty(_currentAnim)) _currentAnim = name;
        }

        public void Play(string name)
        {
            if (_currentAnim == name || !_animations.ContainsKey(name)) return;
            _currentAnim = name;
            _frameIndex = 0;
            _timer = 0f;
        }

        public override void Update()
        {
            if (!_animations.ContainsKey(_currentAnim)) return;
            var frames = _animations[_currentAnim];
            if (frames.Count <= 1) return;

            _timer += Time.DeltaTime;
            if (_timer >= FrameDuration)
            {
                _timer -= FrameDuration;
                _frameIndex = (_frameIndex + 1) % frames.Count;
            }
        }

        public override void Render(Renderer renderer)
        {
            renderer.DrawSprite((int)MathF.Round(Owner.X), (int)MathF.Round(Owner.Y), CurrentSprite);
        }
    }

    // 스프라이트 크기 자동 동기화 AABB 충돌 컴포넌트
    public class BoxCollider : Component
    {
        public float Width { get; private set; }
        public float Height { get; private set; }
        public bool IsTrigger { get; set; } = false;
        public bool IsOneWay { get; set; } = false;

        public override void Update()
        {
            var anim = Owner.GetComponent<SpriteAnimator>();
            if (anim != null)
            {
                Width = anim.Width;
                Height = anim.Height;
            }
        }

        public bool Intersects(BoxCollider other)
        {
            return Owner.X < other.Owner.X + other.Width &&
                   Owner.X + Width > other.Owner.X &&
                   Owner.Y < other.Owner.Y + other.Height &&
                   Owner.Y + Height > other.Owner.Y;
        }
    }

    // ==========================================
    // 4. 게임 데이터 및 씬 루프 (타이틀 > 게임 > 결과 > 상점 > 게임)
    // ==========================================
    public static class GameData
    {
        public static int Stage = 1;
        public static int Coins = 0;
        public static int AttackDamage = 15;
        public static float FireCooldown = 0.16f;
        public static float MoveSpeed = 26f;
        public static bool IsClear = false;
        public static int LastBossHpLeft = 0;
    }

    public abstract class Scene
    {
        public abstract void Enter();
        public abstract void Update();
        public abstract void Render(Renderer renderer);
    }

    public static class SceneManager
    {
        public static Scene CurrentScene { get; private set; } = null!;
        public static void LoadScene(Scene scene)
        {
            CurrentScene = scene;
            CurrentScene.Enter();
        }
    }

    // [씬 1] 타이틀
    public class TitleScene : Scene
    {
        public override void Enter()
        {
            GameData.Stage = 1;
            GameData.Coins = 0;
            GameData.AttackDamage = 15;
            GameData.FireCooldown = 0.16f;
            GameData.MoveSpeed = 26f;
        }

        public override void Update()
        {
            if (Input.GetKeyDown(ConsoleKey.Enter) || Input.GetKeyDown(ConsoleKey.Spacebar))
                SceneManager.LoadScene(new GameScene());
        }

        public override void Render(Renderer r)
        {
            r.DrawText(20, 5, "==============================================");
            r.DrawText(20, 7, "   IWBTB BOSS RUSH : HELL(O) KITTY (.NET 9)   ");
            r.DrawText(20, 9, "==============================================");
            r.DrawText(23, 12, "Controls:");
            r.DrawText(23, 13, "  [A / D] or [Left / Right] : Move");
            r.DrawText(23, 14, "  [W / Space]               : Double Jump");
            r.DrawText(23, 15, "  [J / Z]                   : Shoot (Hold)");
            r.DrawText(24, 19, ">>> Press [ENTER] or [SPACE] to Challenge <<<");
        }
    }

    // [씬 2] 헬로키티 보스전 인게임
    public class GameScene : Scene
    {
        private GameObject _player = null!;
        private GameObject _boss = null!;
        private readonly List<GameObject> _platforms = new();
        private readonly List<GameObject> _bullets = new();
        private readonly List<GameObject> _hazards = new();

        private int _bossHp;
        private int _bossMaxHp;
        private float _bossBaseY = 9f;
        private float _bossTime = 0f;
        private float _patternTimer = 1.5f;
        private int _patternIndex = 0;

        private float _shootTimer = 0f;
        private int _jumpCount = 0;
        private bool _isGrounded = false;
        private const float Gravity = 55f;
        private const float JumpForce = -31f;

        public override void Enter()
        {
            _platforms.Clear();
            _bullets.Clear();
            _hazards.Clear();

            // 1. 플레이어(보시) 생성
            _player = new GameObject { Tag = "Player", X = 8, Y = 18 };
            var pAnim = _player.AddComponent(new SpriteAnimator());
            pAnim.AddAnimation("Idle", new List<string[]> {
                new[] { @" O ", @"/|>", @"/ \" },
                new[] { @" o ", @"/|>", @"/ \" }
            });
            pAnim.AddAnimation("Run", new List<string[]> {
                new[] { @" O ", @"<|>", @"/ \" },
                new[] { @" O ", @"/|>", @" | " }
            });
            pAnim.AddAnimation("Jump", new List<string[]> {
                new[] { @"\O/", @" | ", @"/ \" }
            });
            _player.AddComponent(new BoxCollider());

            // 2. IWBTB 헬로키티 보스 생성 (우측 배치)
            _bossMaxHp = 350 + (GameData.Stage - 1) * 150;
            _bossHp = _bossMaxHp;
            _boss = new GameObject { Tag = "Boss", X = 64, Y = _bossBaseY };
            var bAnim = _boss.AddComponent(new SpriteAnimator());
            bAnim.FrameDuration = 0.25f;
            bAnim.AddAnimation("Idle", new List<string[]> {
                new[] {
                    @" /\_/\ (o)",
                    @"( o.o )   ",
                    @" > ^ <    ",
                    @"/|   |\   ",
                    @" (_|_)    "
                },
                new[] {
                    @" /\_/\ (*)",
                    @"( ^.^ )   ",
                    @" > ^ <    ",
                    @"\|\ /|/   ",
                    @" (_|_)    "
                }
            });
            bAnim.AddAnimation("Attack", new List<string[]> {
                new[] {
                    @" /\_/\ (!)",
                    @"( >.< )==*",
                    @" > O <    ",
                    @"/|   |\   ",
                    @" (_|_)    "
                }
            });
            _boss.AddComponent(new BoxCollider());

            // 3. 단방향 발판 구성 (레이저 회피용 다층 발판 강화)
            CreatePlatform(0, 22, 86, false); // 메인 바닥
            CreatePlatform(8, 17, 16, true);   // 1층 좌측 발판
            CreatePlatform(30, 17, 16, true);  // 1층 중앙 발판
            CreatePlatform(18, 12, 18, true);  // 2층 중앙 발판 (레이저 회피용 안전 구역)
        }

        private void CreatePlatform(float x, float y, int width, bool isOneWay)
        {
            var plat = new GameObject { Tag = "Platform", X = x, Y = y };
            var anim = plat.AddComponent(new SpriteAnimator());
            anim.AddAnimation("Static", new List<string[]> { new[] { new string(isOneWay ? '-' : '=', width) } });
            plat.AddComponent(new BoxCollider { IsOneWay = isOneWay });
            _platforms.Add(plat);
        }

        public override void Update()
        {
            float dt = Time.DeltaTime;
            _bossTime += dt;

            // --- [A] 플레이어 입력 (눌렀을 때 / 누르고 있을 때 / 뗐을 때) ---
            _player.VelX = 0;
            if (Input.GetKey(ConsoleKey.A) || Input.GetKey(ConsoleKey.LeftArrow)) _player.VelX = -GameData.MoveSpeed;
            if (Input.GetKey(ConsoleKey.D) || Input.GetKey(ConsoleKey.RightArrow)) _player.VelX = GameData.MoveSpeed;

            // 점프 (눌렀을 때 2단 점프)
            if ((Input.GetKeyDown(ConsoleKey.W) || Input.GetKeyDown(ConsoleKey.Spacebar)) && _jumpCount < 2)
            {
                _player.VelY = JumpForce;
                _isGrounded = false;
                _jumpCount++;
            }
            // 가변 점프 (키를 뗐을 때 상승 감속)
            if ((Input.GetKeyUp(ConsoleKey.W) || Input.GetKeyUp(ConsoleKey.Spacebar)) && _player.VelY < -8f)
            {
                _player.VelY *= 0.5f;
            }

            // 사격 (눌렀을 때 단발 + 누르고 있을 때 연사)
            _shootTimer -= dt;
            if (Input.GetKeyDown(ConsoleKey.J) || Input.GetKeyDown(ConsoleKey.Z) ||
               ((Input.GetKey(ConsoleKey.J) || Input.GetKey(ConsoleKey.Z)) && _shootTimer <= 0f))
            {
                SpawnBullet(_player.X + 3, _player.Y + 1);
                _shootTimer = GameData.FireCooldown;
            }

            // --- [B] 플레이어 물리 및 발판 충돌 ---
            float prevY = _player.Y;
            _player.VelY += Gravity * dt;
            _player.X = Math.Clamp(_player.X + _player.VelX * dt, 0, 58);
            _player.Y += _player.VelY * dt;
            _player.Update();

            var pCol = _player.GetComponent<BoxCollider>()!;
            _isGrounded = false;

            foreach (var plat in _platforms)
            {
                plat.Update();
                var oCol = plat.GetComponent<BoxCollider>()!;
                if (pCol.Intersects(oCol))
                {
                    if (oCol.IsOneWay)
                    {
                        if (_player.VelY > 0 && prevY + pCol.Height <= plat.Y + 0.6f)
                        {
                            _player.Y = plat.Y - pCol.Height;
                            _player.VelY = 0;
                            _isGrounded = true;
                            _jumpCount = 0;
                        }
                    }
                    else if (_player.VelY > 0)
                    {
                        _player.Y = plat.Y - pCol.Height;
                        _player.VelY = 0;
                        _isGrounded = true;
                        _jumpCount = 0;
                    }
                }
            }

            var pAnim = _player.GetComponent<SpriteAnimator>()!;
            if (!_isGrounded) pAnim.Play("Jump");
            else if (MathF.Abs(_player.VelX) > 0.1f) pAnim.Play("Run");
            else pAnim.Play("Idle");

            // --- [C] 헬로키티 보스 AI & 4종 탄막/레이저 패턴 (난이도 밸런싱 적용) ---
            _boss.Y = _bossBaseY + MathF.Sin(_bossTime * 2.0f) * 4.5f;
            _boss.Update();
            var bCol = _boss.GetComponent<BoxCollider>()!;
            var bAnim = _boss.GetComponent<SpriteAnimator>()!;

            _patternTimer -= dt;
            if (_patternTimer <= 0f)
            {
                bAnim.Play("Attack");
                ExecuteBossPattern(_patternIndex % 4);
                _patternIndex++;
                // 패턴 간 쿨타임 여유 확보
                _patternTimer = Math.Max(1.7f, 2.5f - (GameData.Stage - 1) * 0.15f);
            }
            else if (_patternTimer < 1.2f)
            {
                bAnim.Play("Idle");
            }

            // --- [D] 총알 업데이트 및 보스 피격 ---
            for (int i = _bullets.Count - 1; i >= 0; i--)
            {
                var b = _bullets[i];
                b.X += b.VelX * dt;
                b.Update();
                var bulCol = b.GetComponent<BoxCollider>()!;

                if (bulCol.Intersects(bCol))
                {
                    _bossHp -= GameData.AttackDamage;
                    _bullets.RemoveAt(i);
                    if (_bossHp <= 0)
                    {
                        GameData.IsClear = true;
                        GameData.LastBossHpLeft = 0;
                        GameData.Coins += 25 + GameData.Stage * 10;
                        SceneManager.LoadScene(new ResultScene());
                        return;
                    }
                }
                else if (b.X > 85)
                {
                    _bullets.RemoveAt(i);
                }
            }

            // --- [E] 보스 탄막 & 레이저 업데이트 ---
            for (int i = _hazards.Count - 1; i >= 0; i--)
            {
                var h = _hazards[i];
                h.Timer += dt;

                if (h.Tag == "AimHeart")
                {
                    h.X += h.VelX * dt;
                    h.Y += h.VelY * dt;
                }
                else if (h.Tag == "MiniKitty")
                {
                    h.Y += h.VelY * dt;
                    h.X = h.BaseX + MathF.Sin(h.Timer * 4.5f) * 3.0f;
                }
                else if (h.Tag == "LaserWarn")
                {
                    // [난이도 조절] 경고 시간 1.25초로 상향 & 발사 0.35초 전부터 위치 고정(락온)하여 회피 시간 보장
                    if (h.Timer < 0.9f)
                    {
                        h.Y = _boss.Y + 2;
                    }

                    if (h.Timer >= 1.25f)
                    {
                        SpawnLaserBeam(h.Y);
                        _hazards.RemoveAt(i);
                        continue;
                    }
                }
                else if (h.Tag == "LaserBeam")
                {
                    // [난이도 조절] 레이저 지속 시간 0.35초로 단축
                    if (h.Timer >= 0.35f)
                    {
                        _hazards.RemoveAt(i);
                        continue;
                    }
                }

                h.Update();
                var hCol = h.GetComponent<BoxCollider>()!;

                if (h.Tag != "LaserWarn" && pCol.Intersects(hCol))
                {
                    GameData.IsClear = false;
                    GameData.LastBossHpLeft = _bossHp;
                    GameData.Coins += 5;
                    SceneManager.LoadScene(new ResultScene());
                    return;
                }

                if (h.X < -10 || h.Y > 25 || h.Y < -5)
                    _hazards.RemoveAt(i);
            }
        }

        private void SpawnBullet(float x, float y)
        {
            var b = new GameObject { Tag = "Bullet", X = x, Y = y, VelX = 58f };
            var anim = b.AddComponent(new SpriteAnimator());
            anim.AddAnimation("Fly", new List<string[]> { new[] { "=>" } });
            b.AddComponent(new BoxCollider { IsTrigger = true });
            _bullets.Add(b);
        }

        private void ExecuteBossPattern(int pattern)
        {
            float bx = _boss.X - 2;
            float by = _boss.Y + 2;

            switch (pattern)
            {
                case 0: // 패턴 1: 플레이어 조준 3연속 하트탄 (속도 하향)
                    for (int k = 0; k < 3; k++)
                    {
                        float dx = (_player.X - bx);
                        float dy = (_player.Y - by) + (k - 1) * 3.5f;
                        float len = MathF.Sqrt(dx * dx + dy * dy);
                        float speed = 22f + GameData.Stage * 1.5f;
                        CreateHeart(bx, by, (dx / len) * speed, (dy / len) * speed);
                    }
                    break;

                case 1: // 패턴 2: 위치 락온 경고선 후 얇은 극대 레이저 발사
                    var warn = new GameObject { Tag = "LaserWarn", X = 0, Y = by };
                    var wAnim = warn.AddComponent(new SpriteAnimator());
                    wAnim.AddAnimation("Warn", new List<string[]> {
                        new[] { " . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . " },
                        new[] { " ! ! ! ! ! ! ! ! ! ! ! ! ! ! ! ! ! ! ! ! ! ! ! ! ! ! ! ! ! ! ! " }
                    });
                    warn.AddComponent(new BoxCollider { IsTrigger = true });
                    _hazards.Add(warn);
                    break;

                case 2: // 패턴 3: 하늘에서 흔들리며 떨어지는 미니 키티 레인 (간격 넓힘)
                    for (int x = 6; x <= 54; x += 12)
                    {
                        var mk = new GameObject { Tag = "MiniKitty", X = x, BaseX = x, Y = 1, VelY = 10.5f };
                        var mAnim = mk.AddComponent(new SpriteAnimator());
                        mAnim.AddAnimation("Fall", new List<string[]> {
                            new[] { @"^.^", @"(o)" },
                            new[] { @"o.o", @"(o)" }
                        });
                        mk.AddComponent(new BoxCollider { IsTrigger = true });
                        _hazards.Add(mk);
                    }
                    break;

                case 3: // 패턴 4: 부채꼴 웨이브 하트 난사 (탄수 4발로 축소 & 간격 확보)
                    float[] angles = { -0.32f, -0.11f, 0.11f, 0.32f };
                    foreach (float ang in angles)
                    {
                        float speed = 21f;
                        CreateHeart(bx, by, -MathF.Cos(ang) * speed, MathF.Sin(ang) * speed);
                    }
                    break;
            }
        }

        private void CreateHeart(float x, float y, float vx, float vy)
        {
            var h = new GameObject { Tag = "AimHeart", X = x, Y = y, VelX = vx, VelY = vy };
            var anim = h.AddComponent(new SpriteAnimator());
            anim.AddAnimation("Pulse", new List<string[]> { new[] { "<3" }, new[] { "♥" } });
            h.AddComponent(new BoxCollider { IsTrigger = true });
            _hazards.Add(h);
        }

        private void SpawnLaserBeam(float y)
        {
            // [난이도 조절] 레이저 두께를 3줄에서 2줄로 축소하여 점프/숙이기 회피 용이하게 개선
            var beam = new GameObject { Tag = "LaserBeam", X = 0, Y = y };
            var anim = beam.AddComponent(new SpriteAnimator());
            anim.FrameDuration = 0.08f;
            anim.AddAnimation("Fire", new List<string[]> {
                new[] {
                    new string('#', 64),
                    new string('=', 64)
                },
                new[] {
                    new string('=', 64),
                    new string('#', 64)
                }
            });
            beam.AddComponent(new BoxCollider { IsTrigger = true });
            _hazards.Add(beam);
        }

        public override void Render(Renderer r)
        {
            // 상단 보스 체력바 UI
            int barWidth = 40;
            int filled = (int)Math.Clamp((float)_bossHp / _bossMaxHp * barWidth, 0, barWidth);
            string hpBar = "[" + new string('█', filled) + new string('░', barWidth - filled) + "]";
            r.DrawText(2, 0, $"HELL(O) KITTY Lv.{GameData.Stage} {hpBar} {_bossHp}/{_bossMaxHp}");
            r.DrawText(2, 1, $"COINS: {GameData.Coins} | ATK: {GameData.AttackDamage} | SPD: {GameData.MoveSpeed:F0}");

            foreach (var p in _platforms) p.Render(r);
            foreach (var b in _bullets) b.Render(r);
            foreach (var h in _hazards) h.Render(r);
            _boss.Render(r);
            _player.Render(r);
        }
    }

    // [씬 3] 결과 화면
    public class ResultScene : Scene
    {
        public override void Enter() { }

        public override void Update()
        {
            if (Input.GetKeyDown(ConsoleKey.Enter))
            {
                if (GameData.IsClear) GameData.Stage++;
                SceneManager.LoadScene(new ShopScene());
            }
        }

        public override void Render(Renderer r)
        {
            r.DrawText(26, 7, GameData.IsClear ? "*** BOSS DEFEATED! CLEAR! ***" : "=== YOU DIED (GAME OVER) ===");
            if (!GameData.IsClear)
                r.DrawText(26, 9, $"Boss Remaining HP : {GameData.LastBossHpLeft}");
            r.DrawText(26, 11, $"Total Coins       : {GameData.Coins}");
            r.DrawText(26, 12, $"Next Challenge    : Stage {GameData.Stage + (GameData.IsClear ? 1 : 0)}");
            r.DrawText(24, 16, "[ Press ENTER to Enter the Shop ]");
        }
    }

    // [씬 4] 상점 화면 -> 다시 게임 씬으로 루프
    public class ShopScene : Scene
    {
        private string _msg = "Upgrade your stats before fighting Hell(o) Kitty!";

        public override void Enter() { }

        public override void Update()
        {
            if (Input.GetKeyDown(ConsoleKey.D1))
            {
                if (GameData.Coins >= 15)
                {
                    GameData.Coins -= 15;
                    GameData.AttackDamage += 6;
                    _msg = "Attack Power Upgraded! (+6 DMG)";
                }
                else _msg = "Not enough coins! (Need 15)";
            }
            if (Input.GetKeyDown(ConsoleKey.D2))
            {
                if (GameData.Coins >= 15)
                {
                    GameData.Coins -= 15;
                    GameData.FireCooldown = Math.Max(0.06f, GameData.FireCooldown - 0.025f);
                    _msg = "Rapid Fire Upgraded!";
                }
                else _msg = "Not enough coins! (Need 15)";
            }
            if (Input.GetKeyDown(ConsoleKey.D3))
            {
                if (GameData.Coins >= 10)
                {
                    GameData.Coins -= 10;
                    GameData.MoveSpeed += 4f;
                    _msg = "Move Speed Upgraded! (+4 SPD)";
                }
                else _msg = "Not enough coins! (Need 10)";
            }
            if (Input.GetKeyDown(ConsoleKey.Enter))
            {
                SceneManager.LoadScene(new GameScene()); // 상점 -> 게임 루프 완성
            }
        }

        public override void Render(Renderer r)
        {
            r.DrawText(30, 5, "=== BOSHY'S UPGRADE SHOP ===");
            r.DrawText(32, 7, $"Your Coins: {GameData.Coins}");
            r.DrawText(20, 10, $"[1] Attack Damage +6  (Current: {GameData.AttackDamage})   - 15 Coins");
            r.DrawText(20, 12, $"[2] Fire Rate Up      (Cooldown: {GameData.FireCooldown:F2}s) - 15 Coins");
            r.DrawText(20, 14, $"[3] Move Speed +4     (Current: {GameData.MoveSpeed:F0})   - 10 Coins");
            r.DrawText(20, 17, $"Status: {_msg}");
            r.DrawText(23, 20, "[ Press ENTER to Fight Boss Again ]");
        }
    }

    // ==========================================
    // 5. 메인 엔트리 포인트
    // ==========================================
    class Program
    {
        static void Main()
        {
            Renderer renderer = new Renderer(86, 24);
            SceneManager.LoadScene(new TitleScene());

            while (true)
            {
                Time.Update();
                Input.Update();

                if (Input.GetKeyDown(ConsoleKey.Escape)) break;

                SceneManager.CurrentScene.Update();

                renderer.Clear();
                SceneManager.CurrentScene.Render(renderer);
                renderer.Present();

                Thread.Sleep(16); // 약 60 FPS
            }
        }
    }
}
