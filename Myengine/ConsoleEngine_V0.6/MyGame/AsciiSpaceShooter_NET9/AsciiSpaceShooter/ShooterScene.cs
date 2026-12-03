using System;
using System.Collections.Generic;
using System.IO;
using ConsoleEngine;

// AsciiCanvas의 결과를 엔진 Screen으로 전달한다. 콘솔 출력은 엔진이 담당한다.
internal static class ArtRenderer
{
    public static void Draw(Screen screen, AsciiCanvas canvas)
    {
        using var reader = new StringReader(canvas.ToString());
        for (int y = 0; y < canvas.Height; y++)
            screen.DrawText(0, y, reader.ReadLine() ?? "");
    }
}

internal sealed class TitleScene : Scene
{
    public override void Input(ConsoleKey key)
    {
        if (key == ConsoleKey.Enter) ChangeTo(new ShooterScene());
        if (key == ConsoleKey.Escape) QuitGame();
    }
    public override void Render(Screen screen)
    {
        var art = new AsciiCanvas(64, 28);
        art.Draw(Shapes.Spaceship, 28, 12);
        art.Draw(Shapes.AlienUfo, 12, 6);
        art.Draw(Shapes.Star, 48, 7);
        ArtRenderer.Draw(screen, art);
        screen.DrawText(22, 3, "ASCII SPACE SHOOTER");
        screen.DrawText(19, 20, "ENTER : START  ESC : EXIT");
        screen.DrawText(13, 22, "WASD / ARROWS : MOVE   SPACE : FIRE");
    }
}

internal sealed class ShooterScene : Scene
{
    const int W = 64, H = 28, Top = 3;
    readonly AsciiCanvas canvas = new AsciiCanvas(W, H);
    readonly Random random = new Random();
    readonly List<Actor> enemies = new List<Actor>();
    readonly List<Actor> bullets = new List<Actor>();
    readonly List<Actor> hostile = new List<Actor>();
    readonly Shape shot = new Shape(new[] { "|" });
    readonly Shape enemyShot = new Shape(new[] { "v" });
    readonly Shape dot = new Shape(new[] { "." });
    readonly Actor player = new Actor(Shapes.Spaceship, 28, 21);
    int hp = 5, score;
    float elapsed, spawn, fireCooldown, invincible, enemyFire;
    bool paused;

    public override void Input(ConsoleKey key)
    {
        if (key == ConsoleKey.Escape) { ChangeTo(new TitleScene()); return; }
        if (key == ConsoleKey.P) { paused = !paused; return; }
        if (paused || hp <= 0) return;
        switch (key)
        {
            case ConsoleKey.A: case ConsoleKey.LeftArrow: player.X -= 2; break;
            case ConsoleKey.D: case ConsoleKey.RightArrow: player.X += 2; break;
            case ConsoleKey.W: case ConsoleKey.UpArrow: player.Y--; break;
            case ConsoleKey.S: case ConsoleKey.DownArrow: player.Y++; break;
            case ConsoleKey.Spacebar:
                if (fireCooldown <= 0) { bullets.Add(new Actor(shot, player.X + 3, player.Y - 1)); fireCooldown = .15f; }
                break;
        }
        player.X = Math.Clamp(player.X, 1, W - 1 - player.Art.Width);
        player.Y = Math.Clamp(player.Y, Top, H - 1 - player.Art.Height);
    }
    public override void Update(float dt)
    {
        if (paused || hp <= 0) return;
        elapsed += dt; spawn -= dt; fireCooldown -= dt; invincible -= dt; enemyFire -= dt;
        int level = 1 + (int)(elapsed / 20);
        if (spawn <= 0)
        {
            enemies.Add(new Actor(Shapes.AlienUfo, random.Next(1, W - Shapes.AlienUfo.Width), Top));
            spawn = Math.Max(.45f, 1.8f - level * .15f);
        }
        if (enemyFire <= 0 && enemies.Count > 0)
        {
            Actor e = enemies[random.Next(enemies.Count)];
            hostile.Add(new Actor(enemyShot, e.X + 4, e.Y + e.Art.Height));
            enemyFire = Math.Max(.35f, 1.5f - level * .1f);
        }
        // 속도는 초당 문자 칸 수. 각 프레임에 실제 dt를 적용한다.
        foreach (Actor b in bullets) b.Y -= 22 * dt;
        foreach (Actor b in hostile) b.Y += 11 * dt;
        foreach (Actor e in enemies) e.Y += Math.Min(7, 2 + level * .45f) * dt;
        for (int i = bullets.Count - 1; i >= 0; i--)
        {
            Actor b = bullets[i];
            if (b.Y < Top) { bullets.RemoveAt(i); continue; }
            for (int j = enemies.Count - 1; j >= 0; j--)
            {
                if (!b.Hits(enemies[j])) continue;
                enemies.RemoveAt(j); bullets.RemoveAt(i); score += 100; break;
            }
        }
        for (int i = enemies.Count - 1; i >= 0; i--)
        {
            Actor e = enemies[i];
            if (e.Hits(player) || e.Y + e.Art.Height >= H - 1)
            { enemies.RemoveAt(i); Damage(); }
        }
        for (int i = hostile.Count - 1; i >= 0; i--)
        {
            Actor b = hostile[i];
            if (b.Hits(player)) { hostile.RemoveAt(i); Damage(); }
            else if (b.Y >= H - 1) hostile.RemoveAt(i);
        }
        if (hp <= 0) ChangeTo(new ResultScene(score, elapsed));
    }
    void Damage() { if (invincible > 0 || hp <= 0) return; hp--; invincible = .9f; }
    public override void Render(Screen screen)
    {
        canvas.Clear();
        for (int i = 0; i < 24; i++) canvas.Draw(dot, 1 + (i * 17) % (W - 2), Top + (i * 11 + (int)(elapsed * 3)) % (H - Top - 1));
        canvas.Draw(Shapes.Star, 53, 5);
        foreach (Actor e in enemies) e.Draw(canvas);
        foreach (Actor b in bullets) b.Draw(canvas);
        foreach (Actor b in hostile) b.Draw(canvas);
        if (invincible <= 0 || (int)(elapsed * 12) % 2 == 0) player.Draw(canvas);
        ArtRenderer.Draw(screen, canvas);
        screen.DrawText(0, 0, $"HP: {hp}/5   SCORE: {score:000000}   LEVEL: {1 + (int)(elapsed / 20)}   TIME: {elapsed:0}s");
        screen.DrawText(0, 1, "WASD/ARROWS: MOVE   SPACE: FIRE   P: PAUSE   ESC: MENU");
        screen.DrawText(0, 2, new string('-', W));
        screen.DrawText(0, H - 1, new string('-', W));
        if (paused) screen.DrawText(20, 14, "PAUSED - P TO RESUME");
    }
    sealed class Actor
    {
        public readonly Shape Art;
        public float X, Y;
        public Actor(Shape art, float x, float y) { Art = art; X = x; Y = y; }
        public void Draw(AsciiCanvas target) => target.Draw(Art, (int)X, (int)Y);
        public bool Hits(Actor other) => Shape.CellsOverlap(Art, (int)X, (int)Y, other.Art, (int)other.X, (int)other.Y);
    }
}

internal sealed class ResultScene : Scene
{
    readonly int score;
    readonly float time;
    public ResultScene(int score, float time) { this.score = score; this.time = time; }
    public override void Input(ConsoleKey key)
    {
        if (key == ConsoleKey.Enter || key == ConsoleKey.R) ChangeTo(new ShooterScene());
        if (key == ConsoleKey.Escape) ChangeTo(new TitleScene());
    }
    public override void Render(Screen screen)
    {
        var art = new AsciiCanvas(64, 28);
        art.Draw(Shapes.Cat, 28, 14);
        ArtRenderer.Draw(screen, art);
        screen.DrawText(27, 5, "GAME OVER");
        screen.DrawText(23, 8, $"FINAL SCORE: {score}");
        screen.DrawText(23, 10, $"SURVIVED: {time:0}s");
        screen.DrawText(16, 21, "ENTER / R: RETRY   ESC: MENU");
    }
}
