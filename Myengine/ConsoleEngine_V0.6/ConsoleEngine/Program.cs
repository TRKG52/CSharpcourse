using ConsoleEngine;

internal static class Program
{
    static void Main() => new SceneGame(64, 28, new TitleScene(), 30).Run();
}
