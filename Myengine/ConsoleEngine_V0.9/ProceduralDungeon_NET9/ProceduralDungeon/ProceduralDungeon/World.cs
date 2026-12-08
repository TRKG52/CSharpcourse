namespace ProceduralDungeon;
public readonly record struct Pos(int X, int Y)
{
    public static Pos operator +(Pos a, Pos b) => new(a.X+b.X,a.Y+b.Y);
    public static Pos operator *(Pos a,int n) => new(a.X*n,a.Y*n);
    public int Distance(Pos b) => Math.Abs(X-b.X)+Math.Abs(Y-b.Y);
    public static readonly Pos[] Directions = [new(1,0),new(-1,0),new(0,1),new(0,-1)];
}
public enum TileType { Empty, Wall, Floor, Corridor, Door, Spawn, Exit, Trap, Chest }
public readonly record struct Tile(TileType Type)
{
    public bool Walkable => Type is not (TileType.Empty or TileType.Wall);
}
public sealed class TileMap(int width,int height)
{
    public int Width {get;}=width;
    public int Height {get;}=height;
    private readonly Tile[,] tiles=new Tile[width,height];
    public bool Inside(Pos p)=>p.X>=0&&p.Y>=0&&p.X<Width&&p.Y<Height;
    public Tile this[Pos p] {get=>tiles[p.X,p.Y];set=>tiles[p.X,p.Y]=value;}
    public void Set(Pos p,TileType t)=>this[p]=new(t);
    public bool Walkable(Pos p)=>Inside(p)&&this[p].Walkable;
}
public enum RoomType { Start, Normal, Treasure, Trap, Exit }
public sealed class Room(int id,int x,int y,int width,int height)
{
    public int Id {get;}=id;
    public int X {get;}=x;
    public int Y {get;}=y;
    public int Width {get;}=width;
    public int Height {get;}=height;
    public Pos CenterPosition=>new(X+Width/2,Y+Height/2);
    public RoomType Type {get;set;}
    public HashSet<int> ConnectedRooms {get;}=[];
    public HashSet<Pos> Doors {get;}=[];
    public bool Visited {get;set;}
    public bool Contains(Pos p)=>p.X>=X&&p.X<X+Width&&p.Y>=Y&&p.Y<Y+Height;
}
public sealed record Corridor(int From,int To,List<Pos> CenterLine);
public sealed class BSPNode(int x,int y,int w,int h)
{
    public int X=x,Y=y,W=w,H=h;
    public BSPNode? Left,Right;
    public Room? Room;
}
public sealed class Dungeon(int seed)
{
    public int Seed {get;}=seed;
    public TileMap Map {get;}=new(500,500);
    public List<Room> Rooms {get;}=[];
    public List<Corridor> Corridors {get;}=[];
    public Pos Spawn,Exit;
    public long GenerationMs;
    public Room? RoomAt(Pos p)=>Rooms.Find(r=>r.Contains(p));
}
