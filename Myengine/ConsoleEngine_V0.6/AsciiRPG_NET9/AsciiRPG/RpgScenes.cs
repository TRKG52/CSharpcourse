using ConsoleEngine;
using System.IO;

// All art passes through the original AsciiCanvas, then through engine Screen.
internal static class Art
{
    public static void Text(AsciiCanvas c, int x, int y, string s) => c.Draw(new Shape(new[] { s }), x, y);
    public static void Present(Screen s, AsciiCanvas c)
    {
        using var r = new StringReader(c.ToString());
        for (int y = 0; y < c.Height; y++) s.DrawText(0, y, r.ReadLine() ?? "");
    }
    public static AsciiCanvas Canvas() => new(72, 30);
    public static void Frame(AsciiCanvas c)
    {
        Text(c,0,0,"+"+new string('-',70)+"+");
        Text(c,0,29,"+"+new string('-',70)+"+");
        for(int y=1;y<29;y++){Text(c,0,y,"|");Text(c,71,y,"|");}
    }
}
internal sealed class Hero
{
    public int Level=1, XP, HP=40, Gold=15, Potions=3, Sword, Armor, Kills, X=2, Y=2;
    public int MaxHP => 40+(Level-1)*10;
    public int Attack => 8+(Level-1)*3+Sword*4;
    public int Defense => Armor*2;
    public int NextXP => Level*20;
    public string Reward(int xp,int gold)
    {
        XP+=xp; Gold+=gold; Kills++; string result=$"Victory! +{xp} XP, +{gold} gold.";
        while(XP>=NextXP){XP-=NextXP;Level++;HP=MaxHP;result+=" Level up!";}
        return result;
    }
}
internal sealed class Enemy
{
    public readonly string Name; public readonly Shape Sprite; public readonly int MaxHP, Attack, XP, Gold; public readonly bool Boss;
    public int HP;
    public Enemy(string name,Shape sprite,int hp,int attack,int xp,int gold,bool boss=false)
    {Name=name;Sprite=sprite;HP=MaxHP=hp;Attack=attack;XP=xp;Gold=gold;Boss=boss;}
    public static Enemy Create(int kind) => kind switch
    {
        0 => new("Slime", new Shape(new[]{"  ___  "," /o oL ","(_____)"}),18,5,12,9),
        1 => new("Forest Wolf",new Shape(new[]{" /L /L ","( o o )"," /___L "," /   L "}),30,8,20,16),
        2 => new("Stone Golem",new Shape(new[]{" [###] ","[|o o|]","[|###|]","  | |  "}),46,11,30,25),
        _ => new("Alien King",Shapes.AlienUfo,110,17,80,100,true)
    };
}
internal sealed class TitleScene : Scene
{
    public override void Input(ConsoleKey k){if(k==ConsoleKey.Enter)ChangeTo(new FieldScene(new Hero()));else if(k==ConsoleKey.Escape)QuitGame();}
    public override void Render(Screen s)
    {
        var c=Art.Canvas();Art.Frame(c);Art.Text(c,23,3,"ASCII RPG: STAR KINGDOM");
        c.Draw(Shapes.Star,33,6);c.Draw(Shapes.Tree,8,12);c.Draw(Shapes.House,49,12);c.Draw(Shapes.Cat,32,15);
        Art.Text(c,15,23,"Explore, level up, and defeat the Alien King!");Art.Text(c,23,26,"ENTER: Start   ESC: Quit");Art.Present(s,c);
    }
}
internal sealed class FieldScene : Scene
{
    readonly Hero h; readonly Random rng=new(); readonly AsciiCanvas c=Art.Canvas();
    string message="Visit T for town. Explore the forest to gain XP."; bool leaving;
    const int MW=30,MH=16;
    public FieldScene(Hero hero){h=hero;}
    static bool Wall(int x,int y) => x==0||y==0||x==MW-1||y==MH-1||(x==12&&y>=3&&y<=10&&y!=6)||(y==11&&x>=17&&x<=25&&x!=21);
    public override void Input(ConsoleKey k)
    {
        if(leaving)return;
        if(k==ConsoleKey.Escape){leaving=true;ChangeTo(new TitleScene());return;}
        if(k==ConsoleKey.E){Interact();return;}
        int dx=0,dy=0;
        switch(k){case ConsoleKey.W:case ConsoleKey.UpArrow:dy=-1;break;case ConsoleKey.S:case ConsoleKey.DownArrow:dy=1;break;case ConsoleKey.A:case ConsoleKey.LeftArrow:dx=-1;break;case ConsoleKey.D:case ConsoleKey.RightArrow:dx=1;break;default:return;}
        int x=h.X+dx,y=h.Y+dy;if(Wall(x,y))return;h.X=x;h.Y=y;
        if((x==3&&y==3)||(x==27&&y==2)){Interact();return;}
        if(x>5&&rng.Next(100)<16){leaving=true;int kind=x<14?0:x<22?rng.Next(2):rng.Next(1,3);ChangeTo(new BattleScene(h,Enemy.Create(kind)));}
        else message=x<=5?"Safe area. Town heals you for free.":"Monsters may appear on each step.";
    }
    void Interact()
    {
        if(Math.Abs(h.X-3)+Math.Abs(h.Y-3)<=1){leaving=true;ChangeTo(new ShopScene(h));}
        else if(Math.Abs(h.X-27)+Math.Abs(h.Y-2)<=1){if(h.Level<4){message="Boss gate requires Level 4.";return;}leaving=true;ChangeTo(new BattleScene(h,Enemy.Create(3)));}
        else message="Stand on or next to T (town) or B (boss gate).";
    }
    public override void Render(Screen s)
    {
        c.Clear();Art.Frame(c);Art.Text(c,2,1,$"LV {h.Level}  HP {h.HP}/{h.MaxHP}  XP {h.XP}/{h.NextXP}  GOLD {h.Gold}  POT {h.Potions}");
        for(int y=0;y<MH;y++)for(int x=0;x<MW;x++)Art.Text(c,2+x*2,4+y,Wall(x,y)?"##":x<=5?"..":". ");
        Art.Text(c,8,7,"T ");Art.Text(c,56,6,"B ");Art.Text(c,2+h.X*2,4+h.Y,"@ ");
        c.Draw(Shapes.Tree,3,20);c.Draw(Shapes.House,20,20);c.Draw(Shapes.Star,61,20);
        Art.Text(c,35,21,"@: Hero   T: Town   B: Boss");Art.Text(c,35,23,"WASD / Arrows: Move");Art.Text(c,35,24,"E: Interact   ESC: Menu");Art.Text(c,2,27,message);Art.Present(s,c);
    }
}
internal sealed class BattleScene : Scene
{
    readonly Hero h;readonly Enemy e;readonly Random rng=new();string message="Choose your action.";bool done,won;int turn;
    public BattleScene(Hero hero,Enemy enemy){h=hero;e=enemy;}
    public override void Input(ConsoleKey k)
    {
        if(done){if(k==ConsoleKey.Enter){if(!won||e.Boss)ChangeTo(new ResultScene(h,won));else ChangeTo(new FieldScene(h));}return;}
        bool guard=false;int damage=0;
        switch(k)
        {
            case ConsoleKey.D1:case ConsoleKey.NumPad1:damage=h.Attack+rng.Next(0,4);message=$"Attack: {damage} damage.";break;
            case ConsoleKey.D2:case ConsoleKey.NumPad2:guard=true;message="Guard!";break;
            case ConsoleKey.D3:case ConsoleKey.NumPad3:if(h.Potions==0||h.HP==h.MaxHP){message="No potion needed or available.";return;}h.Potions--;h.HP=Math.Min(h.MaxHP,h.HP+25);message="Potion used.";break;
            case ConsoleKey.D4:case ConsoleKey.NumPad4:if(e.Boss){message="Cannot flee from the boss.";return;}if(rng.Next(100)<65){done=true;won=true;message="Escaped! ENTER to return.";return;}message="Escape failed!";break;
            case ConsoleKey.D5:case ConsoleKey.NumPad5:if(turn%3!=0){message="Power strike recharges every 3 turns.";return;}damage=h.Attack*2;message=$"Power strike: {damage} damage.";break;
            default:return;
        }
        turn++;e.HP=Math.Max(0,e.HP-damage);
        if(e.HP==0){won=done=true;message=h.Reward(e.XP,e.Gold);return;}
        int hit=Math.Max(1,e.Attack+rng.Next(0,3)-h.Defense);if(guard)hit=Math.Max(1,hit/3);h.HP=Math.Max(0,h.HP-hit);message+=$" Enemy hits for {hit}.";if(h.HP==0){done=true;message="You were defeated.";}
    }
    public override void Render(Screen s)
    {
        var c=Art.Canvas();Art.Frame(c);Art.Text(c,27,2,"TURN BASED BATTLE");c.Draw(Shapes.Cat,12,8);c.Draw(e.Sprite,48,8);
        Art.Text(c,5,14,$"Hero LV {h.Level} HP {h.HP}/{h.MaxHP}");Art.Text(c,40,14,$"{e.Name} HP {e.HP}/{e.MaxHP}");
        Art.Text(c,5,16,$"ATK {h.Attack} DEF {h.Defense} POT {h.Potions}");Art.Text(c,3,19,message);
        if(done)Art.Text(c,22,24,"ENTER: Continue");else{Art.Text(c,5,23,"1 Attack   2 Guard   3 Potion   4 Flee");Art.Text(c,5,25,$"5 Power Strike ({(turn%3==0?"READY":$"{3-turn%3} turns")})");}Art.Present(s,c);
    }
}
internal sealed class ShopScene : Scene
{
    readonly Hero h;string message="Welcome, traveler!";bool leaving;
    public ShopScene(Hero hero){h=hero;h.HP=h.MaxHP;}
    public override void Input(ConsoleKey k)
    {
        if(leaving)return;int cost=0;
        switch(k){case ConsoleKey.Escape:case ConsoleKey.Enter:leaving=true;ChangeTo(new FieldScene(h));return;
            case ConsoleKey.D1:case ConsoleKey.NumPad1:cost=10;break;
            case ConsoleKey.D2:case ConsoleKey.NumPad2:cost=25+h.Sword*15;break;
            case ConsoleKey.D3:case ConsoleKey.NumPad3:cost=20+h.Armor*15;break;default:return;}
        if(h.Gold<cost){message="Not enough gold.";return;}h.Gold-=cost;
        if(k==ConsoleKey.D1||k==ConsoleKey.NumPad1)h.Potions++;else if(k==ConsoleKey.D2||k==ConsoleKey.NumPad2)h.Sword++;else h.Armor++;message="Purchase successful!";
    }
    public override void Render(Screen s)
    {
        var c=Art.Canvas();Art.Frame(c);c.Draw(Shapes.House,29,4);Art.Text(c,24,2,"TOWN - INN & SHOP");Art.Text(c,5,12,$"HP {h.HP}/{h.MaxHP} (free heal)  GOLD {h.Gold}");
        Art.Text(c,5,15,$"1. Potion (+25 HP)      10 G   Owned: {h.Potions}");Art.Text(c,5,17,$"2. Sword upgrade (+4)  {25+h.Sword*15} G   Level: {h.Sword}");Art.Text(c,5,19,$"3. Armor upgrade (+2)  {20+h.Armor*15} G   Level: {h.Armor}");Art.Text(c,5,23,message);Art.Text(c,5,26,"ENTER / ESC: Return to field");Art.Present(s,c);
    }
}
internal sealed class ResultScene : Scene
{
    readonly Hero h;readonly bool won;public ResultScene(Hero hero,bool victory){h=hero;won=victory;}
    public override void Input(ConsoleKey k){if(k==ConsoleKey.Enter)ChangeTo(new FieldScene(new Hero()));else if(k==ConsoleKey.Escape)ChangeTo(new TitleScene());}
    public override void Render(Screen s){var c=Art.Canvas();Art.Frame(c);c.Draw(won?Shapes.Star:Shapes.Cat,32,8);Art.Text(c,25,4,won?"KINGDOM SAVED!":"GAME OVER");Art.Text(c,18,16,$"Level {h.Level} | Kills {h.Kills} | Gold {h.Gold}");Art.Text(c,17,24,"ENTER: New game   ESC: Title");Art.Present(s,c);}
}
