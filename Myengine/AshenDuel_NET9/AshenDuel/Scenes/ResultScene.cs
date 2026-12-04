using AshenDuel.Core;
using AshenDuel.Rendering;
namespace AshenDuel.Scenes;
public sealed class ResultScene(SceneManager manager,bool win,double time,int hits,int dodges,int bossHp) : IScene
{
 public void Enter() {} public void Exit() {}
 public void Update(Input i,double dt) { if(i.Pressed(Key.R)) manager.Change(new GameScene(manager)); else if(i.Pressed(Key.Enter)||i.Pressed(Key.Escape)) manager.Change(new TitleScene(manager)); }
 public void Render(Screen s) {
 s.Text(4,4,win?"VICTORY - KNIGHT FELLED":"YOU DIED / DUEL ENDED",win?ConsoleColor.Yellow:ConsoleColor.Red);
 s.Text(4,7,$"Time: {time:F1}s   Hits landed: {hits}");
 s.Text(4,9,$"Successful dodges: {dodges}   Boss HP left: {bossHp}");
 s.Text(4,12,"R - Retry     ENTER - Title",ConsoleColor.Cyan);
 }
}
