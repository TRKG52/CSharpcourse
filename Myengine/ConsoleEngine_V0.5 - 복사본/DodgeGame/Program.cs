using System;
using System.Collections.Generic;
using ConsoleEngine;

// ==========================================
// 1. Entry Point (Program.cs)
// ==========================================
var game = new SceneGame(GameConfig.Width, GameConfig.Height, new TitleScene());
game.ShowStats = true;
game.Run();

// ==========================================
// 2. Configuration & Game State
// ==========================================
public static class GameConfig
{
    public const int Width = 44;
    public const int Height = 20;
}

public class PlayerData
{
    public string PartnerName { get; set; } = "PIKACHU";
    public int Level { get; set; } = 5;
    public int Hp { get; set; } = 45;
    public int MaxHp { get; set; } = 45;
    public int Attack { get; set; } = 12;

    public int Gold { get; set; } = 100;
    public int PokeBalls { get; set; } = 3;
    public int Potions { get; set; } = 2;
    public int CaughtCount { get; set; } = 0;
}

public class MonsterTemplate
{
    public string Name { get; }
    public int MaxHp { get; }
    public int Attack { get; }
    public int GoldReward { get; }
    public double CatchRate { get; }

    public MonsterTemplate(string name, int maxHp, int attack, int goldReward, double catchRate)
    {
        Name = name;
        MaxHp = maxHp;
        Attack = attack;
        GoldReward = goldReward;
        CatchRate = catchRate;
    }
}

public class WildMonster
{
    public string Name { get; }
    public int Hp { get; set; }
    public int MaxHp { get; }
    public int Attack { get; }
    public int GoldReward { get; }
    public double CatchRate { get; }

    public WildMonster(MonsterTemplate template)
    {
        Name = template.Name;
        Hp = template.MaxHp;
        MaxHp = template.MaxHp;
        Attack = template.Attack;
        GoldReward = template.GoldReward;
        CatchRate = template.CatchRate;
    }
}

public static class MonsterDB
{
    private static readonly List<MonsterTemplate> _monsters = new List<MonsterTemplate>
    {
        new MonsterTemplate("PIDGEY", 22, 6, 25, 0.65),
        new MonsterTemplate("RATTATA", 20, 7, 20, 0.70),
        new MonsterTemplate("BULBASAUR", 32, 9, 45, 0.45),
        new MonsterTemplate("CHARMANDER", 30, 11, 50, 0.45),
        new MonsterTemplate("SQUIRTLE", 34, 8, 45, 0.45),
        new MonsterTemplate("EEVEE", 28, 9, 60, 0.40)
    };

    public static WildMonster SpawnRandom()
    {
        int idx = Random.Shared.Next(_monsters.Count);
        return new WildMonster(_monsters[idx]);
    }
}

// ==========================================
// 3. Commands (Implements ConsoleEngine.ICommand)
// ==========================================
public class MoveFieldCommand : ICommand
{
    private readonly FieldScene _scene;
    private readonly int _dx;
    private readonly int _dy;

    public MoveFieldCommand(FieldScene scene, int dx, int dy)
    {
        _scene = scene;
        _dx = dx;
        _dy = dy;
    }

    public void Execute()
    {
        _scene.MovePlayer(_dx, _dy);
    }
}

// ==========================================
// 4. Title Scene
// ==========================================
public class TitleScene : Scene
{
    public override void Input(ConsoleKey key)
    {
        if (key == ConsoleKey.Enter || key == ConsoleKey.Spacebar)
        {
            ChangeTo(new FieldScene(new PlayerData()));
        }
        else if (key == ConsoleKey.Escape)
        {
            QuitGame();
        }
    }

    public override void Update(float deltaTime) { }

    public override void Render(Screen screen)
    {
        screen.DrawText(8, 4, "============================");
        screen.DrawText(10, 6, "P O C K E T  M O N");
        screen.DrawText(12, 7, "C O N S O L E");
        screen.DrawText(8, 9, "============================");

        screen.DrawText(11, 12, "Press ENTER to Start");
        screen.DrawText(12, 14, "Press ESC to Quit");
    }
}

// ==========================================
// 5. Field Scene (Map, Forest Encounter, Shop Trigger)
// ==========================================
public class FieldScene : Scene
{
    private readonly PlayerData _player;
    private int _px = 4;
    private int _py = 7;
    private string _statusMessage = "Explore the grass (^) to find monsters!";

    // Map Legend:
    // '#' : Wall / Tree
    // '.' : Path
    // '^' : Tall Grass (Random Encounter Zone)
    // 'S' : PokeMart / Shop Entrance
    private readonly string[] _map = new string[]
    {
        "########################################",
        "#....#.............^.......#..........S#",
        "#....#....^^^^^....^.......#...........#",
        "#.........^^^^^....^.......######......#",
        "#.........^^^^^........................#",
        "#..................^^^^^^..............#",
        "#....######........^^^^^^..............#",
        "#....#.............^^^^^^.......^^^^^..#",
        "#....#..........................^^^^^..#",
        "#..........^^^^^^^..............^^^^^..#",
        "#..........^^^^^^^.....................#",
        "#..........^^^^^^^........######.......#",
        "#......................................#",
        "########################################"
    };

    public FieldScene(PlayerData player)
    {
        _player = player;
        Keys.Bind(ConsoleKey.UpArrow, new MoveFieldCommand(this, 0, -1));
        Keys.Bind(ConsoleKey.DownArrow, new MoveFieldCommand(this, 0, 1));
        Keys.Bind(ConsoleKey.LeftArrow, new MoveFieldCommand(this, -1, 0));
        Keys.Bind(ConsoleKey.RightArrow, new MoveFieldCommand(this, 1, 0));
    }

    public void MovePlayer(int dx, int dy)
    {
        int nx = _px + dx;
        int ny = _py + dy;

        if (ny < 0 || ny >= _map.Length || nx < 0 || nx >= _map[0].Length)
            return;

        char tile = _map[ny][nx];
        if (tile == '#')
            return;

        _px = nx;
        _py = ny;

        // 1. Check Shop Entrance ('S')
        if (tile == 'S')
        {
            _statusMessage = "Entered PokeMart!";
            PushScene(new ShopScene(_player));
            return;
        }

        // 2. Check Tall Grass Encounter ('^') - 25% chance per step
        if (tile == '^')
        {
            if (Random.Shared.NextDouble() < 0.25)
            {
                WildMonster wild = MonsterDB.SpawnRandom();
                _statusMessage = $"A wild {wild.Name} appeared!";
                PushScene(new BattleScene(_player, wild));
            }
            else
            {
                _statusMessage = "Rustling in the grass...";
            }
        }
        else
        {
            _statusMessage = "Walking safely on the path.";
        }
    }

    public override void Input(ConsoleKey key)
    {
        if (key == ConsoleKey.Escape)
        {
            ChangeTo(new TitleScene());
        }
    }

    public override void Update(float deltaTime) { }

    public override void Render(Screen screen)
    {
        // Render Map
        for (int y = 0; y < _map.Length; y++)
        {
            screen.DrawText(0, y, _map[y]);
        }

        // Render Player
        screen.Draw(_px, _py, '@');

        // Render HUD & Legend
        int hudY = _map.Length + 1;
        screen.DrawText(0, hudY, $"{_player.PartnerName} HP:{_player.Hp}/{_player.MaxHp} | Gold:{_player.Gold}G | Caught:{_player.CaughtCount}");
        screen.DrawText(0, hudY + 1, $"Balls:{_player.PokeBalls} Potions:{_player.Potions} | [^]:Grass [S]:Shop");
        screen.DrawText(0, hudY + 2, $"> {_statusMessage}");
        screen.DrawText(0, hudY + 3, "Arrows: Move | ESC: Title");
    }
}

// ==========================================
// 6. Shop Scene (Buy Balls, Potions, Heal)
// ==========================================
public class ShopScene : Scene
{
    private readonly PlayerData _player;
    private string _message = "Welcome! Select an item to buy.";

    public ShopScene(PlayerData player)
    {
        _player = player;
    }

    public override void Input(ConsoleKey key)
    {
        if (key == ConsoleKey.D1 || key == ConsoleKey.NumPad1)
        {
            if (_player.Gold >= 50)
            {
                _player.Gold -= 50;
                _player.PokeBalls++;
                _message = "Bought 1 PokeBall! (-50G)";
            }
            else
            {
                _message = "Not enough Gold for PokeBall!";
            }
        }
        else if (key == ConsoleKey.D2 || key == ConsoleKey.NumPad2)
        {
            if (_player.Gold >= 40)
            {
                _player.Gold -= 40;
                _player.Potions++;
                _message = "Bought 1 Potion! (-40G)";
            }
            else
            {
                _message = "Not enough Gold for Potion!";
            }
        }
        else if (key == ConsoleKey.D3 || key == ConsoleKey.NumPad3)
        {
            if (_player.Hp == _player.MaxHp)
            {
                _message = "HP is already full!";
            }
            else if (_player.Gold >= 30)
            {
                _player.Gold -= 30;
                _player.Hp = _player.MaxHp;
                _message = "Partner fully healed! (-30G)";
            }
            else
            {
                _message = "Not enough Gold to heal!";
            }
        }
        else if (key == ConsoleKey.D0 || key == ConsoleKey.NumPad0 || key == ConsoleKey.Escape)
        {
            PopScene(); // Exit shop and return to FieldScene
        }
    }

    public override void Update(float deltaTime) { }

    public override void Render(Screen screen)
    {
        screen.Clear();
        screen.DrawText(2, 1, "========================================");
        screen.DrawText(12, 2, "P O K E  M A R T");
        screen.DrawText(2, 3, "========================================");

        screen.DrawText(4, 5, $"Your Gold: {_player.Gold}G | HP: {_player.Hp}/{_player.MaxHp}");
        screen.DrawText(4, 6, $"Bag -> PokeBalls: {_player.PokeBalls} | Potions: {_player.Potions}");

        screen.DrawText(4, 8, "[1] PokeBall   - 50G");
        screen.DrawText(4, 9, "[2] Potion     - 40G (Heals 25 HP)");
        screen.DrawText(4, 10, "[3] Full Heal  - 30G");
        screen.DrawText(4, 12, "[0 / ESC] Leave Shop");

        screen.DrawText(2, 15, $"> {_message}");
    }
}

// ==========================================
// 7. Battle Scene (Turn-based Combat & Catch)
// ==========================================
public class BattleScene : Scene
{
    private readonly PlayerData _player;
    private readonly WildMonster _enemy;
    private string _log1;
    private string _log2 = "Choose an action: [1]-[4]";
    private bool _battleEnded = false;

    public BattleScene(PlayerData player, WildMonster enemy)
    {
        _player = player;
        _enemy = enemy;
        _log1 = $"Wild {_enemy.Name} appeared!";
    }

    public override void Input(ConsoleKey key)
    {
        if (_battleEnded)
        {
            if (key == ConsoleKey.Enter || key == ConsoleKey.Spacebar || key == ConsoleKey.Escape)
            {
                if (_player.Hp <= 0)
                {
                    // Emergency revive with half HP if defeated
                    _player.Hp = _player.MaxHp / 2;
                }
                PopScene(); // Return to FieldScene
            }
            return;
        }

        // [1] Attack
        if (key == ConsoleKey.D1 || key == ConsoleKey.NumPad1)
        {
            int dmg = Math.Max(1, _player.Attack + Random.Shared.Next(-2, 4));
            _enemy.Hp = Math.Max(0, _enemy.Hp - dmg);
            _log1 = $"{_player.PartnerName} attacked for {dmg} DMG!";

            if (_enemy.Hp == 0)
            {
                _player.Gold += _enemy.GoldReward;
                _log2 = $"Defeated {_enemy.Name}! +{_enemy.GoldReward}G (ENTER)";
                _battleEnded = true;
                return;
            }
            EnemyTurn();
        }
        // [2] Throw PokeBall
        else if (key == ConsoleKey.D2 || key == ConsoleKey.NumPad2)
        {
            if (_player.PokeBalls <= 0)
            {
                _log1 = "No PokeBalls left!";
                _log2 = "Choose another action.";
                return;
            }

            _player.PokeBalls--;
            double hpFactor = (double)(_enemy.MaxHp - _enemy.Hp) / _enemy.MaxHp;
            double chance = Math.Min(0.95, _enemy.CatchRate + hpFactor * 0.45);

            if (Random.Shared.NextDouble() < chance)
            {
                _player.CaughtCount++;
                _log1 = $"Gotcha! {_enemy.Name} was caught!";
                _log2 = "Added to Pokedex! (Press ENTER)";
                _battleEnded = true;
            }
            else
            {
                _log1 = $"Oh no! {_enemy.Name} broke free!";
                EnemyTurn();
            }
        }
        // [3] Use Potion
        else if (key == ConsoleKey.D3 || key == ConsoleKey.NumPad3)
        {
            if (_player.Potions <= 0)
            {
                _log1 = "No Potions left!";
                _log2 = "Choose another action.";
                return;
            }
            if (_player.Hp == _player.MaxHp)
            {
                _log1 = "HP is already full!";
                _log2 = "Choose another action.";
                return;
            }

            _player.Potions--;
            int heal = 25;
            _player.Hp = Math.Min(_player.MaxHp, _player.Hp + heal);
            _log1 = $"Used Potion! Recovered {heal} HP.";
            EnemyTurn();
        }
        // [4] Run
        else if (key == ConsoleKey.D4 || key == ConsoleKey.NumPad4)
        {
            if (Random.Shared.NextDouble() < 0.75)
            {
                _log1 = "Got away safely!";
                _log2 = "Press ENTER to return to field.";
                _battleEnded = true;
            }
            else
            {
                _log1 = "Couldn't escape!";
                EnemyTurn();
            }
        }
    }

    private void EnemyTurn()
    {
        int dmg = Math.Max(1, _enemy.Attack + Random.Shared.Next(-2, 3));
        _player.Hp = Math.Max(0, _player.Hp - dmg);
        _log2 = $"Wild {_enemy.Name} dealt {dmg} DMG!";

        if (_player.Hp == 0)
        {
            _log2 = $"{_player.PartnerName} fainted! (Press ENTER)";
            _battleEnded = true;
        }
    }

    public override void Update(float deltaTime) { }

    public override void Render(Screen screen)
    {
        screen.Clear();
        screen.DrawText(2, 1, "========================================");
        screen.DrawText(13, 2, "W I L D  B A T T L E");
        screen.DrawText(2, 3, "========================================");

        // Enemy Status
        screen.DrawText(4, 5, $"[WILD] {_enemy.Name}");
        screen.DrawText(4, 6, $"HP: {_enemy.Hp} / {_enemy.MaxHp}");

        // Player Status
        screen.DrawText(4, 9, $"[YOU]  {_player.PartnerName} (Lv.{_player.Level})");
        screen.DrawText(4, 10, $"HP: {_player.Hp} / {_player.MaxHp}");

        // Battle Logs
        screen.DrawText(2, 12, "----------------------------------------");
        screen.DrawText(3, 13, _log1);
        screen.DrawText(3, 14, _log2);
        screen.DrawText(2, 15, "----------------------------------------");

        // Menu
        if (!_battleEnded)
        {
            screen.DrawText(3, 17, "[1] Attack       [2] Ball (" + _player.PokeBalls + ")");
            screen.DrawText(3, 18, "[3] Potion (" + _player.Potions + ")   [4] Run");
        }
        else
        {
            screen.DrawText(3, 17, "Battle Over! Press ENTER to continue.");
        }
    }
}
