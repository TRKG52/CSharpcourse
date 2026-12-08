using MazeCamera;
if (Console.IsInputRedirected || Console.IsOutputRedirected)
{
    Console.WriteLine("Run in an interactive terminal.");
    return;
}
new Game().Run();
