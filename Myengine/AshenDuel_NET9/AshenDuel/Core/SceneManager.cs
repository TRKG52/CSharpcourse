using AshenDuel.Rendering;
namespace AshenDuel.Core;
public interface IScene
{
    void Enter();
    void Update(Input input, double dt);
    void Render(Screen screen);
    void Exit();
}
public sealed class SceneManager
{
    private IScene? current, pending;
    public bool Running { get; private set; } = true;
    public void Change(IScene scene) => pending=scene;
    public void Stop() => Running=false;
    public void Update(Input input,double dt)
    {
        if(pending is not null) { current?.Exit(); current=pending; pending=null; current.Enter(); }
        current?.Update(input,dt);
    }
    public void Render(Screen screen) => current?.Render(screen);
}
