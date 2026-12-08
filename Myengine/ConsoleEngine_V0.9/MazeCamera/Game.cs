using System.Diagnostics;
namespace MazeCamera;
public sealed class Game
{
    private TileMap map = new(61,41);
    private Point player;
    private readonly Camera camera = new();
    private readonly DoubleBuffer buffer = new();
    private readonly Stopwatch clock = new();
    private int moves, level=1;
    private bool won, running=true;
    private readonly HashSet<Point> visited = new();
    public Game() => Reset();
    private void Reset()
    {
        map=new TileMap(61,41); player=map.Start; moves=0; won=false;
        visited.Clear(); visited.Add(player); clock.Restart();
    }
    public void Run()
    {
        Console.CursorVisible=false;
        try
        {
            Console.Clear();
            while(running)
            {
                while(Console.KeyAvailable) { Handle(Console.ReadKey(true).Key); if(!running) break; }
                if(!running) break;
                try { Render(); }
                catch(ArgumentOutOfRangeException) { /* Window resized during drawing; retry next frame. */ }
                catch(System.IO.IOException) { /* Terminal changed during drawing. */ }
                Thread.Sleep(33);
            }
        }
        finally { Console.CursorVisible=true; Console.ResetColor(); Console.Clear(); }
    }
    private void Handle(ConsoleKey key)
    {
        if(key==ConsoleKey.Escape || key==ConsoleKey.Q) { running=false; return; }
        if(key==ConsoleKey.R) { Reset(); return; }
        if(won) { if(key==ConsoleKey.Enter) { level++; Reset(); } return; }
        Point delta=key switch
        {
            ConsoleKey.W or ConsoleKey.UpArrow => new(0,-1),
            ConsoleKey.S or ConsoleKey.DownArrow => new(0,1),
            ConsoleKey.A or ConsoleKey.LeftArrow => new(-1,0),
            ConsoleKey.D or ConsoleKey.RightArrow => new(1,0),
            _ => new(0,0)
        };
        if(delta==new Point(0,0)) return;
        Point target=new(player.X+delta.X,player.Y+delta.Y);
        if(!map.CanWalk(target)) return;
        player=target; moves++; visited.Add(player);
        if(player==map.Exit) { won=true; clock.Stop(); }
    }
    private void Render()
    {
        int w=Math.Max(1,Console.WindowWidth-1), h=Math.Max(1,Console.WindowHeight-1);
        buffer.Begin(w,h);
        if(w<36 || h<10) { buffer.Put(0,0,"Resize console to at least 37 x 11."); buffer.Present(); return; }
        camera.Follow(player,map,w/2,h-5);
        buffer.Put(0,0,$"MAZE ESCAPE | Stage {level} | Moves {moves} | Time {clock.Elapsed:mm\\:ss}");
        buffer.Put(0,1,$"World {map.Width}x{map.Height} | Player ({player.X},{player.Y}) | Camera ({camera.X},{camera.Y})");
        for(int sy=0;sy<camera.Height;sy++)
        for(int sx=0;sx<camera.Width;sx++)
        {
            Point world=new(camera.X+sx,camera.Y+sy);
            string glyph=world==player ? "@@" : map.Get(world.X,world.Y) switch
            {
                Tile.Wall => "##", Tile.Exit => "EX", _ => visited.Contains(world) ? ".." : "  "
            };
            buffer.Put(sx*2,sy+2,glyph);
        }
        buffer.Put(0,h-3,"@@ Player  ## Wall  .. Trail  EX Exit  \\ Maze");
        buffer.Put(0,h-2,won ? "ESCAPED! Enter: next maze | R: restart | Q: quit" : "WASD / Arrows: move | R: new maze | Q: quit");
        buffer.Put(0,h-1,won ? "Congratulations!" : "Reach EX at the bottom-right of the world.");
        buffer.Present();
    }
}
