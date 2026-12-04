namespace AshenDuel.Rendering;
public sealed class Screen
{
    public int Width {get;} public int Height {get;}
    private readonly char[,] chars;
    private readonly ConsoleColor[,] colors;
    public double[,] Depth {get;}
    public Screen(int w,int h) { Width=w; Height=h; chars=new char[h,w]; colors=new ConsoleColor[h,w]; Depth=new double[h,w]; Clear(); }
    public void Clear() { for(int y=0;y<Height;y++) for(int x=0;x<Width;x++) { chars[y,x]=' '; colors[y,x]=ConsoleColor.Gray; Depth[y,x]=double.PositiveInfinity; } }
    // Smaller depth wins, independently for every screen cell.
    public void Pixel(int x,int y,char c,ConsoleColor color,double depth)
    {
        if(x<0||x>=Width||y<0||y>=Height||depth>=Depth[y,x]) return;
        Depth[y,x]=depth; chars[y,x]=c; colors[y,x]=color;
    }
    public void Text(int x,int y,string s,ConsoleColor color=ConsoleColor.White)
    { for(int i=0;i<s.Length;i++) Pixel(x+i,y,s[i],color,double.NegativeInfinity); }
    public void Present()
    {
        Console.SetCursorPosition(0,0);
        ConsoleColor last=Console.ForegroundColor;
        var run=new System.Text.StringBuilder();
        for(int y=0;y<Height;y++)
        {
            Console.SetCursorPosition(0,y);
            for(int x=0;x<Width;x++)
            {
                var color=colors[y,x];
                if(color!=last) { Console.Write(run.ToString()); run.Clear(); Console.ForegroundColor=color; last=color; }
                run.Append(chars[y,x]);
            }
            Console.Write(run.ToString()); run.Clear();
        }
    }
}
