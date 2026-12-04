using System.Diagnostics;
using AshenDuel.Core;
using AshenDuel.Rendering;
using AshenDuel.Scenes;
if(!OperatingSystem.IsWindows()) { Console.WriteLine("Windows is required for keyboard state polling."); return; }
if(Console.IsOutputRedirected) { Console.Error.WriteLine("Run in an interactive console."); return; }
var input=new Input(); var manager=new SceneManager(); manager.Change(new TitleScene(manager));
var clock=Stopwatch.StartNew(); double previous=clock.Elapsed.TotalSeconds;
Screen? screen=null;
try
{
    Console.Title="Ashen Duel"; Console.CursorVisible=false; Console.BackgroundColor=ConsoleColor.Black; Console.Clear();
    while(manager.Running)
    {
        double start=clock.Elapsed.TotalSeconds,dt=Math.Clamp(start-previous,0,.05); previous=start;
        int w=Math.Min(100,Console.WindowWidth-1),h=Math.Min(32,Console.WindowHeight-1);
        if(w<55||h<22) { Console.Clear(); Console.Write("Enlarge console to at least 56 x 23."); Thread.Sleep(250); continue; }
        if(screen is null||screen.Width!=w||screen.Height!=h) { Console.Clear(); screen=new Screen(w,h); }
        // Drain buffered console events so key repeats do not accumulate.
        while(Console.KeyAvailable) Console.ReadKey(true);
        input.Update(); manager.Update(input,dt); screen.Clear(); manager.Render(screen); screen.Present();
        int sleep=(int)((1.0/30-(clock.Elapsed.TotalSeconds-start))*1000); if(sleep>0) Thread.Sleep(sleep);
    }
}
finally { Console.ResetColor(); Console.CursorVisible=true; Console.Clear(); }
