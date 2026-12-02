using ConsoleEngine;

// 플레이어를 점프시키는 명령
class JumpCommand : ICommand
{
    private readonly PlayScene _scene;

    public JumpCommand(PlayScene scene)
    {
        _scene = scene;
    }

    public void Execute()
    {
        _scene.JumpPlayer();
    }
}
