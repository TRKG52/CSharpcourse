using ConsoleEngine;

// 결과: 성공·실패와 도달 높이. R은 다시, Enter·Esc는 타이틀로
class ResultScene : Scene
{
    private readonly bool _cleared;
    private readonly int _height;

    public ResultScene(bool cleared, int height)
    {
        _cleared = cleared;
        _height = height;
    }

    public override void Input(ConsoleKey key)
    {
        if (key == ConsoleKey.R) ChangeTo(new PlayScene());
        if (key == ConsoleKey.Enter || key == ConsoleKey.Escape) ChangeTo(new TitleScene());
    }

    public override void Update(float deltaTime) { }

    public override void Render(Screen screen)
    {
        screen.DrawText(9, 7, _cleared ? "CLEAR!" : "GAME OVER");
        screen.DrawText(9, 9, $"HEIGHT {_height}m");
        screen.DrawText(5, 12, "R: retry  ENTER: title");
    }
}
