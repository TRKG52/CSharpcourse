using System.Diagnostics;
namespace ProceduralDungeon;
public sealed class DungeonGenerator
{
    private Random rng=null!;
    private Dungeon dungeon=null!;
    private bool[,] blocked=null!;
    private readonly record struct Port(Pos Door,Pos Direction){public Pos Outside=>Door+Direction*2;}
    public Dungeon Generate(int seed)
    {
        var timer=Stopwatch.StartNew();rng=new(seed);
        for(int attempt=0;attempt<12;attempt++)
        {
            dungeon=new(seed);blocked=new bool[500,500];
            var root=new BSPNode(2,2,496,496);Split(root);BuildRooms(root);
            if(!ConnectTree(root))continue;
            AddLoops();BuildWalls();AssignRoles();
            if(DungeonValidator.Validate(dungeon,out _)){dungeon.GenerationMs=timer.ElapsedMilliseconds;return dungeon;}
        }
        throw new InvalidOperationException($"Could not generate valid dungeon: seed {seed}");
    }
    private void Split(BSPNode n)
    {
        const int min=25;
        if(Math.Max(n.W,n.H)<=85&& (Math.Min(n.W,n.H)<50||rng.NextDouble()<0.65))return;
        bool vertical=n.W>=2*min&&(n.H<2*min||n.W>n.H*1.25|| (n.H<=n.W*1.25&&rng.Next(2)==0));
        int length=vertical?n.W:n.H;if(length<2*min)return;
        int lo=Math.Max(min,length/3),hi=Math.Min(length-min,length*2/3);
        int cut=rng.Next(lo,hi+1);
        n.Left=vertical?new(n.X,n.Y,cut,n.H):new(n.X,n.Y,n.W,cut);
        n.Right=vertical?new(n.X+cut,n.Y,n.W-cut,n.H):new(n.X,n.Y+cut,n.W,n.H-cut);
        Split(n.Left);Split(n.Right);
    }
    private void BuildRooms(BSPNode n)
    {
        if(n.Left!=null){BuildRooms(n.Left);BuildRooms(n.Right!);return;}
        int w=rng.Next(15,Math.Min(40,n.W-6)+1),h=rng.Next(15,Math.Min(40,n.H-6)+1);
        int x=rng.Next(n.X+3,n.X+n.W-w-2),y=rng.Next(n.Y+3,n.Y+n.H-h-2);
        var r=new Room(dungeon.Rooms.Count,x,y,w,h);n.Room=r;dungeon.Rooms.Add(r);
        for(int yy=y;yy<y+h;yy++)for(int xx=x;xx<x+w;xx++)
            dungeon.Map.Set(new(xx,yy),xx==x||yy==y||xx==x+w-1||yy==y+h-1?TileType.Wall:TileType.Floor);
        // Reserve room plus one tile: a 3-wide corridor center cannot touch the room.
        for(int yy=y-1;yy<=y+h;yy++)for(int xx=x-1;xx<=x+w;xx++)blocked[xx,yy]=true;
    }
    private List<Room> Leaves(BSPNode n)
    {
        if(n.Room is Room room)return new List<Room>{room};
        var result=Leaves(n.Left!);result.AddRange(Leaves(n.Right!));return result;
    }
    private bool ConnectTree(BSPNode n)
    {
        if(n.Room!=null)return true;
        if(!ConnectTree(n.Left!)||!ConnectTree(n.Right!))return false;
        var pairs=from a in Leaves(n.Left!) from b in Leaves(n.Right!) orderby a.CenterPosition.Distance(b.CenterPosition) select (a,b);
        foreach(var (a,b) in pairs)if(Connect(a,b))return true;return false;
    }
    private static Port[] Ports(Room r)=>[new(new(r.X,r.CenterPosition.Y),new(-1,0)),new(new(r.X+r.Width-1,r.CenterPosition.Y),new(1,0)),new(new(r.CenterPosition.X,r.Y),new(0,-1)),new(new(r.CenterPosition.X,r.Y+r.Height-1),new(0,1))];
    private bool Allowed(Pos p)=>p.X>=2&&p.Y>=2&&p.X<498&&p.Y<498&&!blocked[p.X,p.Y];
    private bool Connect(Room a,Room b)
    {
        if(a.ConnectedRooms.Contains(b.Id))return false;
        var pairs=from p in Ports(a) from q in Ports(b) orderby p.Outside.Distance(q.Outside) select (p,q);
        foreach(var (p,q) in pairs)
        {
            var path=PathFinder.Route(p.Outside,q.Outside,Allowed);if(path==null)continue;
            foreach(var point in path)Carve(point);
            OpenPort(a,p);OpenPort(b,q);
            a.ConnectedRooms.Add(b.Id);b.ConnectedRooms.Add(a.Id);
            dungeon.Corridors.Add(new(a.Id,b.Id,[p.Door,p.Door+p.Direction,..path,q.Door+q.Direction,q.Door]));return true;
        }
        return false;
    }
    private void Carve(Pos p)
    {
        for(int y=-1;y<=1;y++)for(int x=-1;x<=1;x++){var t=p+new Pos(x,y);if(dungeon.Map[t].Type==TileType.Empty)dungeon.Map.Set(t,TileType.Corridor);}
    }
    private void OpenPort(Room r,Port p)
    {
        var tangent=new Pos(p.Direction.Y,p.Direction.X);
        for(int i=-1;i<=1;i++){var d=p.Door+tangent*i;dungeon.Map.Set(d,TileType.Door);r.Doors.Add(d);var outside=d+p.Direction;if(dungeon.Map[outside].Type==TileType.Empty)dungeon.Map.Set(outside,TileType.Corridor);}
    }
    private void AddLoops()
    {
        int target=Math.Max(1,dungeon.Rooms.Count/5),count=0;
        foreach(var a in dungeon.Rooms.OrderBy(_=>rng.Next()))
        {
            var b=dungeon.Rooms.Where(r=>r!=a&&!a.ConnectedRooms.Contains(r.Id)).OrderBy(r=>r.CenterPosition.Distance(a.CenterPosition)).Take(4).OrderBy(_=>rng.Next()).FirstOrDefault();
            if(b!=null&&Connect(a,b)&&++count>=target)break;
        }
    }
    private void BuildWalls()
    {
        var m=dungeon.Map;
        for(int y=1;y<499;y++)for(int x=1;x<499;x++)if(m[new(x,y)].Type==TileType.Corridor)
            for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++){var p=new Pos(x+dx,y+dy);if(m[p].Type==TileType.Empty)m.Set(p,TileType.Wall);}
    }
    private void AssignRoles()
    {
        var m=dungeon.Map;var start=dungeon.Rooms[rng.Next(dungeon.Rooms.Count)];start.Type=RoomType.Start;dungeon.Spawn=start.CenterPosition;m.Set(dungeon.Spawn,TileType.Spawn);
        foreach(var r in dungeon.Rooms.Where(r=>r!=start))
        {
            double roll=rng.NextDouble();r.Type=roll<.12?RoomType.Treasure:roll<.32?RoomType.Trap:RoomType.Normal;
            // Preserve a two-tile perimeter and a central cross connecting every door.
            if(r.Type==RoomType.Normal&&rng.NextDouble()<.35)Place(r,TileType.Wall,rng.Next(2,10));
        }
        var dist=PathFinder.Distances(m,dungeon.Spawn);
        var exit=dungeon.Rooms.Where(r=>r!=start).OrderByDescending(r=>dist[r.CenterPosition.X,r.CenterPosition.Y]).First();
        exit.Type=RoomType.Exit;dungeon.Exit=exit.CenterPosition;m.Set(dungeon.Exit,TileType.Exit);
        foreach(var r in dungeon.Rooms){if(r.Type==RoomType.Treasure)Place(r,TileType.Chest,rng.Next(1,4));if(r.Type==RoomType.Trap)Place(r,TileType.Trap,rng.Next(4,12));}
    }
    private void Place(Room r,TileType type,int count)
    {
        var m=dungeon.Map;var c=r.CenterPosition;
        for(int i=0;i<count*20&&count>0;i++)
        {
            var p=new Pos(rng.Next(r.X+3,r.X+r.Width-3),rng.Next(r.Y+3,r.Y+r.Height-3));
            if(Math.Abs(p.X-c.X)<=1||Math.Abs(p.Y-c.Y)<=1||m[p].Type!=TileType.Floor)continue;
            m.Set(p,type);count--;
        }
    }
}
