using System.Numerics;
using AshenDuel.Core;
using AshenDuel.Rendering;
using AshenDuel.Combat;
namespace AshenDuel.Scenes;
public sealed class GameScene(SceneManager manager) : IScene
{
 const float ArenaW=44,ArenaH=13;
 readonly Fighter player=new(new(9,7),100), boss=new(new(34,7),360);
 readonly Random rng=new();
 Vector2 facing=Vector2.UnitX, rollDir, aim;
 BossState state=BossState.Approach;
 BossMove move;
 double timer, elapsed, roll, action, attackDelay, healDelay, flash, bossFlash, stamina=100, regenDelay;
 int potions=3, hits,dodges, damage; float reach;
 bool resolved, phaseAnnounced;
 string message="The knight approaches.";
 double messageTime=3;
 bool Phase2=>boss.Hp<=180;
 public void Enter() {} public void Exit() {}
 static Vector2 Unit(Vector2 v)=>v.LengthSquared()>.0001f?Vector2.Normalize(v):Vector2.Zero;
 static Vector2 Clamp(Vector2 v)=>Vector2.Clamp(v,new(1,1),new(ArenaW-1,ArenaH-1));
 void Say(string text){ message=text; messageTime=2.2; }
 bool Spend(double cost){ if(stamina<cost){Say("Not enough stamina!");return false;} stamina-=cost;regenDelay=.65;return true; }
 public void Update(Input i,double dt){
  if(i.Pressed(Key.Escape)){ End(false);return; }
  elapsed+=dt; messageTime-=dt; flash-=dt;bossFlash-=dt;regenDelay-=dt;
  if(regenDelay<=0&&roll<=0&&action<=0) stamina=Math.Min(100,stamina+27*dt);
  Vector2 dir=Unit(new((i.Down(Key.D)||i.Down(Key.Right)?1:0)-(i.Down(Key.A)||i.Down(Key.Left)?1:0),(i.Down(Key.S)||i.Down(Key.Down)?1:0)-(i.Down(Key.W)||i.Down(Key.Up)?1:0)));
  if(dir!=Vector2.Zero&&action<=0&&roll<=0) facing=dir;
  if(roll>0){player.Position=Clamp(player.Position+rollDir*(float)(17*dt));roll-=dt;}
  else if(action>0){
   action-=dt;
   if(attackDelay>0){attackDelay-=dt;if(attackDelay<=0) PlayerStrike();}
   if(healDelay>0){healDelay-=dt;if(healDelay<=0){player.Hp=Math.Min(player.MaxHp,player.Hp+45);Say("Flask restored HP.");}}
  } else if(i.Pressed(Key.Space)&&Spend(25)) { roll=.38;rollDir=dir==Vector2.Zero?facing:dir;Say("Dodge!"); }
  else if(i.Pressed(Key.J)&&Spend(16)){action=.46;attackDelay=.16;damage=24;reach=4.2f;}
  else if(i.Pressed(Key.K)&&Spend(30)){action=.85;attackDelay=.39;damage=48;reach=4.8f;}
  else if(i.Pressed(Key.F)&&potions>0&&player.Hp<100){potions--;action=1.05;healDelay=.8;Say("Drinking flask...");}
  else player.Position=Clamp(player.Position+dir*(float)(6.5*dt));
  if(boss.Hp<=0){End(true);return;}
  if(Phase2&&!phaseAnnounced){phaseAnnounced=true;Say("PHASE II - THE KNIGHT ENRAGES!");}
  UpdateBoss(dt);
  if(player.Hp<=0) End(false);
 }
 void End(bool win)=>manager.Change(new ResultScene(manager,win,elapsed,hits,dodges,boss.Hp));
 void PlayerStrike(){
  if(Vector2.Distance(player.Position,boss.Position)<=reach){boss.Damage(damage);hits++;bossFlash=.18;Say($"Hit! {damage} damage.");}
  else Say("Attack missed.");
 }
 void UpdateBoss(double dt){
  Vector2 delta=player.Position-boss.Position; float dist=delta.Length();timer-=dt;
  switch(state){
   case BossState.Approach:
    if(dist>5.3f){boss.Position=Clamp(boss.Position+Unit(delta)*(float)((Phase2?5.1:3.7)*dt));}
    else {move=(BossMove)rng.Next(Phase2?3:2);aim=Unit(delta);if(aim==Vector2.Zero)aim=Vector2.UnitX;state=BossState.Windup;timer=move switch{BossMove.Sweep=>Phase2?.58:.88,BossMove.Thrust=>Phase2?.48:.72,_=>1.05};Say($"Incoming {move.ToString().ToUpperInvariant()}!");}
    break;
   case BossState.Windup:
    if(timer<=0){state=BossState.Strike;timer=.23;resolved=false;}
    break;
   case BossState.Strike:
    if(!resolved){resolved=true;if(InDanger(player.Position)){if(roll>0){dodges++;Say("Perfect dodge!");}else{player.Damage(move switch{BossMove.Sweep=>24,BossMove.Thrust=>32,_=>42});flash=.3;attackDelay=0;healDelay=0;action=.3;Say("You were hit!");}}}
    if(timer<=0){state=BossState.Recovery;timer=Phase2?.82:1.25;}
    break;
   case BossState.Recovery: if(timer<=0)state=BossState.Approach;break;
  }
 }
 bool InDanger(Vector2 pos){
  Vector2 d=pos-boss.Position;float along=Vector2.Dot(d,aim);float side=Math.Abs(d.X*aim.Y-d.Y*aim.X);
  return move switch{BossMove.Sweep=>d.Length()<=6.3f,BossMove.Thrust=>along>=0&&along<=10&&side<=1.8f,_=>d.Length()<=8};
 }
 static string Bar(double value,double max,int width){int n=(int)Math.Clamp(Math.Round(value/max*width),0,width);return new string('#',n)+new string('-',width-n);}
 public void Render(Screen s){
  s.Text(1,0,$"HP [{Bar(player.Hp,100,18)}] {player.Hp,3}   Flask:{potions}",ConsoleColor.Green);
  s.Text(1,1,$"ST [{Bar(stamina,100,18)}] {(int)stamina,3}   {elapsed:F1}s",ConsoleColor.Yellow);
  s.Text(1,2,$"BOSS [{Bar(boss.Hp,360,22)}] {boss.Hp,3} P{(Phase2?2:1)}",ConsoleColor.Red);
  int left=2,top=5,w=s.Width-4,h=s.Height-10;
  int X(float x)=>left+(int)Math.Round(x/ArenaW*(w-1));
  int Y(float y)=>top+(int)Math.Round(y/ArenaH*(h-1));
  for(int y=0;y<h;y++)for(int x=0;x<w;x++){
   bool edge=x==0||y==0||x==w-1||y==h-1;
   s.Pixel(left+x,top+y,edge?'#':(x+y)%4==0?'.':' ',edge?ConsoleColor.DarkGray:ConsoleColor.DarkBlue,50);
   if(!edge&&(state is BossState.Windup or BossState.Strike) && InDanger(new Vector2(x*ArenaW/(w-1),y*ArenaH/(h-1)))) s.Pixel(left+x,top+y,state==BossState.Strike?'*':':',state==BossState.Strike?ConsoleColor.Red:ConsoleColor.DarkYellow,30);
  }
  void Draw(Vector2 p,string[] art,ConsoleColor color){int x=X(p.X),y=Y(p.Y);for(int r=0;r<art.Length;r++)for(int c=0;c<art[r].Length;c++)if(art[r][c]!=' '){int px=x+c-art[r].Length/2,py=y+r-art.Length+1;if(px>left&&px<left+w-1&&py>top&&py<top+h-1)s.Pixel(px,py,art[r][c],color,10-p.Y*.3);} }
  Draw(boss.Position,new[]{" /M\\ ","[O#O]"," / \\ "},bossFlash>0?ConsoleColor.White:state==BossState.Windup?ConsoleColor.Yellow:Phase2?ConsoleColor.Magenta:ConsoleColor.Red);
  Draw(player.Position,new[]{" @ ","/|\\","/ \\"},flash>0?ConsoleColor.Red:roll>0?ConsoleColor.White:ConsoleColor.Cyan);
  if(attackDelay>0||action>0&&healDelay<=0&&damage>0){int x=X(player.Position.X),y=Y(player.Position.Y);s.Pixel(x+(boss.Position.X>=player.Position.X?2:-2),y-1,'/',ConsoleColor.White,2);}
  s.Text(1,s.Height-4,$"{state} / {move} | SPACE: {(roll>0?"DODGE":"READY")}",ConsoleColor.Cyan);
  s.Text(1,s.Height-3,messageTime>0?message:"Watch the boss and manage stamina.",ConsoleColor.Yellow);
  s.Text(1,s.Height-2,"WASD move | J/K attack | SPACE dodge | F heal");
  s.Text(1,s.Height-1,"ESC quit | @ you | M boss | : danger | * strike",ConsoleColor.DarkGray);
 }
}
