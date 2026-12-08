using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace SnapPlatformer;
static class Program
{
    static void Main()
    {
        if (!OperatingSystem.IsWindows()) { Console.WriteLine("Windows console required."); return; }
        Console.OutputEncoding = Encoding.UTF8;
        try { Console.CursorVisible = false; new Game().Run(); }
        finally { Console.Write("\x1b[0m"); Console.CursorVisible = true; }
    }
}
static class Input
{
    [DllImport("user32.dll")] static extern short GetAsyncKeyState(int key);
    public static bool Down(int key) => (GetAsyncKeyState(key) & 0x8000) != 0;
}
record struct Platform(int X, int Y, int Length);
record struct Particle(float X,float Y,float VX,float VY,float Life);
sealed class Enemy(float x, int floor, float left, float right)
{
    public float X=x, Left=left, Right=right, Direction=-1;
    public int Floor=floor;
}
sealed class RewardBlock(int x,int y,bool hidden=false)
{
    public int X=x,Y=y; public bool Used, Hidden=hidden;
}
record struct Pickup(int X,int Y,bool Shield);
enum Scene { Title, Game, Result }
sealed class Camera
{
    public float X, Y;
    public void Follow(float x,float y,int width,int height,float dt)
    {
        float tx = Math.Clamp(X, x-width*.64f,x-width*.36f);
        float ty = Math.Clamp(Y, y-height*.68f,y-height*.32f);
        X += (Math.Clamp(tx,0,Math.Max(0,Game.WorldWidth-width))-X)*(1-MathF.Exp(-7*dt));
        Y += (Math.Clamp(ty,0,Math.Max(0,Game.WorldHeight-height))-Y)*(1-MathF.Exp(-7*dt));
    }
}
sealed class Screen
{
    readonly string[,] back; readonly ConsoleColor[,] colors;
    public int W {get;} public int H {get;}
    public Screen(int w,int h){W=w;H=h;back=new string[h,w];colors=new ConsoleColor[h,w]; Clear();}
    public void Clear(){for(int y=0;y<H;y++)for(int x=0;x<W;x++){back[y,x]="  ";colors[y,x]=ConsoleColor.DarkGray;}}
    public void Put(int x,int y,string s,ConsoleColor c){if(x>=0&&x<W&&y>=0&&y<H){back[y,x]=s.Length==1?s+" ":s[..2];colors[y,x]=c;}}
    public void Text(int x,int y,string s,ConsoleColor c){for(int i=0;i<s.Length;i+=2)Put(x+i/2,y,s.Substring(i,Math.Min(2,s.Length-i)),c);}
    // Compose entire back buffer, then submit one ANSI frame at the home position.
    public void Present(){var b=new StringBuilder("\x1b[H"); ConsoleColor? last=null; int[] ansi={30,34,32,36,31,35,33,37,90,94,92,96,91,95,93,97};for(int y=0;y<H;y++){if(y>0)b.Append("\r\n");for(int x=0;x<W;x++){var c=colors[y,x];if(c!=last){b.Append("\x1b[").Append(ansi[(int)c]).Append('m');last=c;}b.Append(back[y,x]);}}b.Append("\x1b[0m");Console.Write(b.ToString());}
}
sealed class Game
{
    public const float Speed=10; public const int WorldWidth=205, WorldHeight=40; const float Goal=202;
    readonly List<Platform> platforms=new(); readonly List<(int X,int Y)> coins=new(); readonly List<Particle> particles=new(); readonly Random rng=new(9);
    readonly List<Enemy> enemies=new(); readonly List<RewardBlock> blocks=new();
    readonly List<Pickup> pickups=new();
    int lives, points, stomps, secrets; bool shield; float invincible, messageTime; string message="";
    Camera camera=new(); Scene scene=Scene.Title; float x,y,vy,time,shake,flash,coyote,jumpBuffer; bool grounded,win,oldJump,oldEnter; int score,falls,jumpCount; const int MaxJumpCount=2; float checkpoint=2;
    public Game(){Build();}
    void Build()
    {
        platforms.Clear();coins.Clear();enemies.Clear();blocks.Clear();pickups.Clear();
        int[] starts={0,25,51,77,103,129,155,181}; int[] levels={30,28,30,26,29,27,30,28};
        for(int i=0;i<starts.Length;i++)
        {
            int len=i==7?24:21, start=starts[i], floor=levels[i];
            platforms.Add(new(start,floor,len));
            for(int j=5;j<len-2;j+=5)coins.Add((start+j,floor-2));
            if(i>0)platforms.Add(new(start-3,floor-5,4));
            if(i>0)enemies.Add(new(start+12,floor,start+6,start+len-2));
            blocks.Add(new(start+8,floor-4));
            if(i==2||i==5)blocks.Add(new(start+16,floor-5,true));
            if(i==1||i==4)pickups.Add(new(start+3,floor-1,true));
            if(i==3||i==6)pickups.Add(new(start+4,floor-1,false));
        }
    }
    void Start(){Build();particles.Clear();camera=new();x=2;y=29;vy=0;time=0;score=0;falls=0;checkpoint=2;grounded=true;jumpCount=0;win=false;shake=flash=coyote=jumpBuffer=0; lives=3;points=stomps=secrets=0;shield=false;invincible=messageTime=0;message="";scene=Scene.Game;}
    void Notify(string text){message=text;messageTime=1.6f;}
    void Hurt(bool fall)
    {
        if(!fall && invincible>0)return;
        if(!fall && shield){shield=false;invincible=1.5f;vy=-8;grounded=false;Notify("SHIELD SAVED YOU!");shake=.25f;return;}
        if(fall)falls++;
        lives--;shake=.3f;flash=.25f;Burst(x,y,18);
        if(lives<=0){win=false;scene=Scene.Result;return;}
        x=checkpoint;var p=platforms.Where(p=>x>=p.X&&x<p.X+p.Length).OrderByDescending(p=>p.Y).First();
        y=p.Y-1;vy=0;jumpCount=0;grounded=true;coyote=jumpBuffer=0;invincible=2;Notify("CHECKPOINT RESPAWN");
    }
    void Burst(float px,float py,int n){for(int i=0;i<n;i++)particles.Add(new(px,py,(float)(rng.NextDouble()-.5)*12,-(float)rng.NextDouble()*8,.25f+(float)rng.NextDouble()*.4f));}
    void Update(float dt,bool jump){time+=dt;invincible=Math.Max(0,invincible-dt);messageTime=Math.Max(0,messageTime-dt);shake=Math.Max(0,shake-dt);flash=Math.Max(0,flash-dt);coyote=grounded?.1f:Math.Max(0,coyote-dt);jumpBuffer=jump?.12f:Math.Max(0,jumpBuffer-dt);if(jumpBuffer>0&&coyote>0&&jumpCount==0)
        {
            vy=-13.5f; jumpCount=1; grounded=false;
            coyote=jumpBuffer=0; Burst(x,y,7);
        }
        else if(jump&&!grounded&&jumpCount<MaxJumpCount)
        {
            // A walk-off also consumes the ground jump; only one air jump is allowed.
            vy=-13.5f; jumpCount=MaxJumpCount;
            coyote=jumpBuffer=0;
            Burst(x,y,15); flash=.15f; shake=.08f;
        }
        float dir=(Input.Down(39)||Input.Down(68)?1:0)-(Input.Down(37)||Input.Down(65)?1:0);x=Math.Clamp(x+dir*Speed*dt,0,WorldWidth-1);float prev=y;vy+=22*dt;y+=vy*dt;grounded=false;
        // Hit reward blocks from below; hidden blocks reveal themselves only on hit.
        if(vy<0)foreach(var block in blocks)
        {
            if(Math.Abs(x-block.X)<.9f && prev>=block.Y+1 && y<=block.Y+1)
            {
                y=block.Y+1;vy=0;
                if(!block.Used){block.Used=true;score+=block.Hidden?5:1;points+=block.Hidden?500:100;if(block.Hidden)secrets++;Burst(block.X,block.Y,18);flash=.2f;Notify(block.Hidden?"SECRET! +5 COINS":"BONUS COIN!");}
                break;
            }
        }
        // One-way platform snap: detect downward crossing of platform top, not just overlap.
        if(vy>=0){float best=float.PositiveInfinity;foreach(var p in platforms)if(x>=p.X&&x<p.X+p.Length&&prev+1<=p.Y+.001f&&y+1>=p.Y)best=Math.Min(best,p.Y);if(!float.IsPositiveInfinity(best)){if(vy>3){Burst(x,best-1,10);shake=.12f;}y=best-1;vy=0;grounded=true;jumpCount=0;if(x>checkpoint+20 && platforms.Any(p=>p.Y==best && x>=p.X+1 && x<p.X+p.Length-1)){checkpoint=x;Notify("CHECKPOINT!");}}}
        for(int i=coins.Count-1;i>=0;i--){var c=coins[i];if(Math.Abs(x-c.X)<1.2f&&Math.Abs(y-c.Y)<1.4f){coins.RemoveAt(i);score++;points+=100;flash=.18f;Burst(c.X,c.Y,8);}}
        for(int i=pickups.Count-1;i>=0;i--){var p=pickups[i];if(Math.Abs(x-p.X)<1 && Math.Abs(y-p.Y)<1.2f){if(p.Shield){shield=true;Notify("SHIELD POWER!");}else{lives=Math.Min(5,lives+1);Notify("EXTRA LIFE!");}points+=250;Burst(p.X,p.Y,15);pickups.RemoveAt(i);}}
        for(int i=enemies.Count-1;i>=0;i--)
        {
            var e=enemies[i];e.X+=e.Direction*2.8f*dt;
            if(e.X<=e.Left||e.X>=e.Right){e.X=Math.Clamp(e.X,e.Left,e.Right);e.Direction=-e.Direction;}
            if(Math.Abs(x-e.X)<.95f && Math.Abs(y-(e.Floor-1))<1.1f)
            {
                if(prev+1<=e.Floor-1+.15f && y+1>=e.Floor-1 && y>=prev){enemies.RemoveAt(i);stomps++;points+=200;vy=-9;grounded=false;jumpCount=1;Burst(e.X,e.Floor-1,20);shake=.12f;Notify("STOMP! +200");}
                else if(invincible<=0){Hurt(false);break;}
            }
        }
        if(scene!=Scene.Game)return;
        if(y>WorldHeight+3)Hurt(true);
        if(scene!=Scene.Game)return;
        if(x>=Goal&&grounded){win=true;points+=1000;scene=Scene.Result;}
        for(int i=particles.Count-1;i>=0;i--){var p=particles[i];p=p with{X=p.X+p.VX*dt,Y=p.Y+p.VY*dt,VY=p.VY+16*dt,Life=p.Life-dt};if(p.Life<=0)particles.RemoveAt(i);else particles[i]=p;}}
    public void Run(){EnableAnsi(); Console.Clear();var clock=Stopwatch.StartNew();double last=clock.Elapsed.TotalSeconds;while(!Input.Down(27)){double now=clock.Elapsed.TotalSeconds;float dt=(float)Math.Clamp(now-last,0,.05);last=now;bool j=Input.Down(32)||Input.Down(38)||Input.Down(87),e=Input.Down(13);if(e&&!oldEnter){if(scene==Scene.Title||scene==Scene.Result)Start();}if(scene==Scene.Game)Update(dt,j&&!oldJump);oldJump=j;oldEnter=e;int w=Math.Min(60,(Console.WindowWidth-1)/2),h=Math.Min(28,Console.WindowHeight-1);if(w>=22&&h>=12){if(scene==Scene.Game)camera.Follow(x,y,w,h-2,dt);Draw(new Screen(w,h));}Thread.Sleep(15);}}
    void Draw(Screen s){int w=s.W,h=s.H;if(scene!=Scene.Game){s.Text(2,3,scene==Scene.Title?"SKYLINE / ADVENTURE":(win?"STAGE CLEAR!":"GAME OVER"),ConsoleColor.Cyan);s.Text(2,5,scene==Scene.Title?"A/D or arrows | SPACE double jump":$"Time {time:F1}s  Coins {score}  Falls {falls}",ConsoleColor.White);if(scene==Scene.Result)s.Text(2,6,$"PTS {points}  Stomps {stomps}  Secrets {secrets}/2",ConsoleColor.Yellow);s.Text(2,7,"ENTER : "+(scene==Scene.Title?"START":"RETRY"),ConsoleColor.Yellow);s.Text(2,9,"ESC : EXIT",ConsoleColor.Gray);s.Present();return;}
        int cx=(int)camera.X,cy=(int)camera.Y;int sx=shake>0?rng.Next(-1,2):0;int sy=shake>0?rng.Next(-1,2):0;
        for(int yy=2;yy<h;yy++)for(int xx=0;xx<w;xx++){int wx=xx+(int)(camera.X*.35f),wy=yy+(int)(camera.Y*.2f);if((wx*17+wy*31)%67==0)s.Put(xx,yy,". ",ConsoleColor.DarkGray);}
        void Tile(float px,float py,string t,ConsoleColor c){int a=(int)MathF.Floor(px)-cx+sx,b=(int)MathF.Floor(py)-cy+2+sy;if(b>=2)s.Put(a,b,t,c);}
        foreach(var p in platforms){for(int i=Math.Max(p.X,cx-2);i<Math.Min(p.X+p.Length,cx+w+2);i++){Tile(i,p.Y,"==",ConsoleColor.Green);Tile(i,p.Y+1,"##",ConsoleColor.DarkGreen);}}
        foreach(var block in blocks)if(!block.Hidden||block.Used)Tile(block.X,block.Y,block.Used?"[]":"??",block.Used?ConsoleColor.DarkGray:ConsoleColor.Yellow);
        foreach(var e in enemies)Tile(e.X,e.Floor-1,"MM",ConsoleColor.Red);
        foreach(var p in pickups)Tile(p.X,p.Y,p.Shield?"SS":"+1",p.Shield?ConsoleColor.Magenta:ConsoleColor.Green);
        foreach(var c in coins)Tile(c.X,c.Y,"()",ConsoleColor.Yellow);foreach(var p in particles)Tile(p.X,p.Y,"* ",ConsoleColor.DarkYellow);for(int i=0;i<5;i++)Tile(Goal,27-i,i==4?">>":"||",ConsoleColor.Magenta);if(invincible<=0 || (int)(invincible*12)%2==0)Tile(x,y,grounded?"@@":"<> ",flash>0?ConsoleColor.Yellow:shield?ConsoleColor.Magenta:ConsoleColor.Cyan);
        s.Text(0,0,$"HP {lives}  COIN {score}  PTS {points}  {time:F1}s",ConsoleColor.White);s.Text(0,1,messageTime>0?message:"A/D MOVE  SPACE x2 JUMP  ESC EXIT",ConsoleColor.Gray);s.Present();}
    [DllImport("kernel32.dll")]static extern IntPtr GetStdHandle(int n);[DllImport("kernel32.dll")]static extern bool GetConsoleMode(IntPtr h,out uint m);[DllImport("kernel32.dll")]static extern bool SetConsoleMode(IntPtr h,uint m);
    static void EnableAnsi(){var h=GetStdHandle(-11);if(GetConsoleMode(h,out uint m))SetConsoleMode(h,m|4);}
}
