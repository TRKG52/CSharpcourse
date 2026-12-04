using AshenDuel.Core;
using AshenDuel.Rendering;
namespace AshenDuel.Scenes;
public sealed class TitleScene(SceneManager manager) : IScene
{
 public void Enter() {} public void Exit() {}
 public void Update(Input i,double dt) { if(i.Pressed(Key.Enter)) manager.Change(new GameScene(manager)); else if(i.Pressed(Key.Escape)) manager.Stop(); }
 public void Render(Screen s) {
 s.Text(4,3,"A S H E N   D U E L",ConsoleColor.Yellow);
 s.Text(4,5,"THE HOLLOW KNIGHT",ConsoleColor.DarkRed);
 s.Text(4,8,"Read the windup. Dodge. Punish the recovery.");
 s.Text(4,10,"WASD / arrows : move     SPACE : dodge");
 s.Text(4,11,"J : light attack   K : heavy attack   F : heal");
 s.Text(4,14,"ENTER - Challenge the knight",ConsoleColor.Green);
 s.Text(4,16,"ESC - Exit",ConsoleColor.DarkGray);
 }
}
