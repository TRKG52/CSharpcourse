using System.Diagnostics;
namespace ProceduralDungeon;
public sealed class Player(Pos spawn)
{
    public Pos Position {get;set;}=spawn;
    public int Gold {get;set;}
    public int Health {get;set;}=100;
    public bool Move(TileMap map,Pos direction){var next=Position+direction;if(!map.Walkable(next))return false;Position=next;return true;}
}
public sealed class InputManager
{
    public IEnumerable<ConsoleKey> Read(){int limit=32;while(limit-->0&&Console.KeyAvailable)yield return Console.ReadKey(true).Key;}
}
public sealed class Game(int? initialSeed)
{
    public Dungeon Dungeon {get;private set;}=null!;
    public Player Player {get;private set;}=null!;
    public int Stage {get;private set;}=1;
    public bool Running {get;private set;}=true;
    public DebugManager Debug {get;}=new();
    public string Message {get;private set;}="";
    private readonly DungeonGenerator generator=new();
    public void Start()=>NewDungeon(initialSeed??Random.Shared.Next(),false);
    private void NewDungeon(int seed,bool carry)
    {
        int gold=carry?Player.Gold:0;Dungeon=generator.Generate(seed);Player=new(Dungeon.Spawn){Gold=gold};
        Dungeon.RoomAt(Player.Position)!.Visited=true;Message="Find the exit (EX).";
    }
    public void Handle(ConsoleKey key)
    {
        switch(key){case ConsoleKey.Escape:Running=false;return;case ConsoleKey.F1:Debug.ShowStats=!Debug.ShowStats;return;case ConsoleKey.F2:Debug.ShowMap=!Debug.ShowMap;return;
        case ConsoleKey.R:Stage=1;NewDungeon(Random.Shared.Next(),false);return;}
        Pos? direction=key switch {ConsoleKey.W or ConsoleKey.UpArrow=>new(0,-1),ConsoleKey.S or ConsoleKey.DownArrow=>new(0,1),ConsoleKey.A or ConsoleKey.LeftArrow=>new(-1,0),ConsoleKey.D or ConsoleKey.RightArrow=>new(1,0),_=>null};
        if(direction is not Pos v||!Player.Move(Dungeon.Map,v))return;
        var p=Player.Position;var room=Dungeon.RoomAt(p);if(room!=null)room.Visited=true;
        switch(Dungeon.Map[p].Type)
        {
            case TileType.Chest:Player.Gold+=25;Dungeon.Map.Set(p,TileType.Floor);Message="Chest: +25 gold";break;
            case TileType.Trap:Player.Health-=10;Dungeon.Map.Set(p,TileType.Floor);Message="Trap: -10 HP";if(Player.Health<=0){Stage=1;NewDungeon(Random.Shared.Next(),false);Message="Defeated. New dungeon.";}break;
            case TileType.Exit:Stage++;NewDungeon(Random.Shared.Next(),true);Message="Stage cleared! New dungeon.";break;
        }
    }
}
public sealed class GameLoop(Game game)
{
    public void Run()
    {
        var input=new InputManager();var renderer=new Renderer();var clock=Stopwatch.StartNew();long last=0;int frames=0;double fps=0;
        Console.CursorVisible=false;
        try{game.Start();while(game.Running){long start=clock.ElapsedMilliseconds;foreach(var key in input.Read()){game.Handle(key);if(!game.Running)break;}if(!game.Running)break;
            renderer.Render(game,fps);frames++;long elapsed=clock.ElapsedMilliseconds-last;if(elapsed>=1000){fps=frames*1000.0/elapsed;frames=0;last=clock.ElapsedMilliseconds;}
            Thread.Sleep((int)Math.Max(1,33-(clock.ElapsedMilliseconds-start)));}}
        finally{Console.ResetColor();Console.CursorVisible=true;}
    }
}
