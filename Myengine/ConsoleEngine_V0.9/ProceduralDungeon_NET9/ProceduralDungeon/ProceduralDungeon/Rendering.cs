namespace ProceduralDungeon;
public sealed class Camera
{
    public int X {get;private set;} public int Y {get;private set;}
    public int Width {get;private set;} public int Height {get;private set;}
    public void Follow(Pos p,TileMap map,int w,int h){Width=Math.Min(map.Width,Math.Max(1,w));Height=Math.Min(map.Height,Math.Max(1,h));X=Math.Clamp(p.X-Width/2,0,map.Width-Width);Y=Math.Clamp(p.Y-Height/2,0,map.Height-Height);}
    public Pos WorldToScreen(Pos p)=>new((p.X-X)*2,p.Y-Y);
    public Pos ScreenToWorld(int tileX,int tileY)=>new(X+tileX,Y+tileY);
}
public readonly record struct Cell(char Glyph,ConsoleColor Color);
public sealed class DoubleBuffer
{
    private Cell[,] front=new Cell[0,0],back=new Cell[0,0];
    public int Width=>back.GetLength(0);public int Height=>back.GetLength(1);
    public void Begin(int w,int h)
    {
        if(w!=Width||h!=Height){front=new Cell[w,h];back=new Cell[w,h];}
        for(int y=0;y<h;y++)for(int x=0;x<w;x++)back[x,y]=new(' ',ConsoleColor.Gray);
    }
    public void Write(int x,int y,string text,ConsoleColor color=ConsoleColor.Gray)
    {
        if(y<0||y>=Height)return;for(int i=0;i<text.Length;i++)if(x+i>=0&&x+i<Width)back[x+i,y]=new(text[i],color);
    }
    public void Present()
    {
        try{
            for(int y=0;y<Height;y++)for(int x=0;x<Width;)
            {
                if(front[x,y]==back[x,y]){x++;continue;}
                int start=x;var color=back[x,y].Color;var text=new System.Text.StringBuilder();
                while(x<Width&&front[x,y]!=back[x,y]&&back[x,y].Color==color){text.Append(back[x,y].Glyph);x++;}
                Console.SetCursorPosition(start,y);Console.ForegroundColor=color;Console.Write(text.ToString());
            }
            (front,back)=(back,front);
        }catch(ArgumentOutOfRangeException){front=new Cell[0,0];back=new Cell[0,0];}catch(IOException){front=new Cell[0,0];back=new Cell[0,0];}
    }
}
public sealed class DebugManager
{
    public bool ShowStats {get;set;} public bool ShowMap {get;set;}
    public string[] Lines(Game g,Camera c,double fps)=>[$"FPS {fps:F1} | Player {g.Player.Position.X},{g.Player.Position.Y} | Camera {c.X},{c.Y}",
        $"Room {g.Dungeon.RoomAt(g.Player.Position)?.Id.ToString()??"-"} | Rooms {g.Dungeon.Rooms.Count} | Visited {g.Dungeon.Rooms.Count(r=>r.Visited)} | Corridors {g.Dungeon.Corridors.Count}",
        $"Seed {g.Dungeon.Seed} | Generation {g.Dungeon.GenerationMs} ms"];
}
public sealed class Renderer
{
    private readonly Camera camera=new();private readonly DoubleBuffer buffer=new();
    private static (string,ConsoleColor) Style(TileType t)=>t switch{
        TileType.Wall=>("##",ConsoleColor.DarkGray),TileType.Floor=>("..",ConsoleColor.DarkYellow),TileType.Corridor=>("  ",ConsoleColor.Gray),TileType.Door=>("[]",ConsoleColor.Cyan),TileType.Spawn=>("SP",ConsoleColor.Green),TileType.Exit=>("EX",ConsoleColor.Green),TileType.Chest=>("$$",ConsoleColor.Yellow),TileType.Trap=>("^^",ConsoleColor.Red),_=>("  ",ConsoleColor.DarkGray)};
    public void Render(Game g,double fps)
    {
        int w=Math.Max(1,Console.WindowWidth-1),h=Math.Max(1,Console.WindowHeight-1);buffer.Begin(w,h);
        if(w<20||h<8){buffer.Write(0,0,"Enlarge console");buffer.Present();return;}
        int header=g.Debug.ShowStats?5:2;var map=g.Dungeon.Map;camera.Follow(g.Player.Position,map,w/2,h-header);
        buffer.Write(0,0,$"STAGE {g.Stage} | HP {g.Player.Health} | GOLD {g.Player.Gold} | {g.Message}",ConsoleColor.White);
        buffer.Write(0,1,"WASD/Arrows Move | F1 Debug | F2 Map | R Reset | Esc Quit",ConsoleColor.Cyan);
        if(g.Debug.ShowStats){var lines=g.Debug.Lines(g,camera,fps);for(int i=0;i<lines.Length;i++)buffer.Write(0,i+2,lines[i]);}
        if(g.Debug.ShowMap) MiniMap(g,header,w/2,h-header);
        else{
            for(int y=0;y<camera.Height;y++)for(int x=0;x<camera.Width;x++){
                var p=camera.ScreenToWorld(x,y);var (glyph,color)=Style(map[p].Type);buffer.Write(x*2,y+header,glyph,color);}
            var s=camera.WorldToScreen(g.Player.Position);buffer.Write(s.X,s.Y+header,"@@",ConsoleColor.White);
        }
        buffer.Present();
    }
    private void MiniMap(Game g,int header,int w,int h)
    {
        var m=g.Dungeon.Map;w=Math.Min(w,m.Width);h=Math.Min(h,m.Height);
        for(int y=0;y<h;y++)for(int x=0;x<w;x++){
            int x0=x*m.Width/w,x1=(x+1)*m.Width/w,y0=y*m.Height/h,y1=(y+1)*m.Height/h;
            bool room=false,road=false;for(int yy=y0;yy<y1;yy++)for(int xx=x0;xx<x1;xx++){
                var t=m[new(xx,yy)].Type;room|=t is TileType.Floor or TileType.Spawn or TileType.Exit or TileType.Chest or TileType.Trap;road|=t is TileType.Corridor or TileType.Door;}
            buffer.Write(x*2,y+header,room?"##":road?"++":"  ",room?ConsoleColor.DarkYellow:ConsoleColor.Cyan);
        }
        // Inverse of the integer block boundaries above.
        Pos Project(Pos p)=>new(((p.X+1)*w-1)/m.Width*2,((p.Y+1)*h-1)/m.Height+header);
        var e=Project(g.Dungeon.Exit);buffer.Write(e.X,e.Y,"EX",ConsoleColor.Green);var s=Project(g.Player.Position);buffer.Write(s.X,s.Y,"@@",ConsoleColor.White);
    }
}
