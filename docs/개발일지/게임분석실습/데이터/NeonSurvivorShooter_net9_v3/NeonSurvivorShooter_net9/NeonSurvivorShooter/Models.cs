using System.Text.Json.Serialization;

namespace NeonSurvivorShooter;

public class GameData
{
    [JsonPropertyName("initialState")]
    public InitialState InitialState { get; set; } = new();

    [JsonPropertyName("playerDefaults")]
    public PlayerDefaults PlayerDefaults { get; set; } = new();

    [JsonPropertyName("bulletDefaults")]
    public BulletDefaults BulletDefaults { get; set; } = new();

    [JsonPropertyName("gemDefaults")]
    public GemDefaults GemDefaults { get; set; } = new();

    [JsonPropertyName("enemies")]
    public List<EnemyConfig> Enemies { get; set; } = [];

    [JsonPropertyName("upgrades")]
    public List<UpgradeConfig> Upgrades { get; set; } = [];
}

public class InitialState
{
    [JsonPropertyName("stage")] public int Stage { get; set; } = 1;
    [JsonPropertyName("stageKills")] public int StageKills { get; set; } = 0;
    [JsonPropertyName("stageTargetKills")] public int StageTargetKills { get; set; } = 15;
    [JsonPropertyName("totalKills")] public int TotalKills { get; set; } = 0;
    [JsonPropertyName("gold")] public int Gold { get; set; } = 50;
    [JsonPropertyName("bannerTimer")] public int BannerTimer { get; set; } = 120;
    [JsonPropertyName("bannerText")] public string BannerText { get; set; } = "STAGE 1 START";
}

public class PlayerDefaults
{
    [JsonPropertyName("radius")] public double Radius { get; set; } = 16;
    [JsonPropertyName("speed")] public double Speed { get; set; } = 4.2;
    [JsonPropertyName("hp")] public double Hp { get; set; } = 100;
    [JsonPropertyName("maxHp")] public double MaxHp { get; set; } = 100;
    [JsonPropertyName("fireRate")] public int FireRate { get; set; } = 22;
    [JsonPropertyName("damage")] public int Damage { get; set; } = 20;
    [JsonPropertyName("bulletSpeed")] public double BulletSpeed { get; set; } = 10;
    [JsonPropertyName("multishot")] public int Multishot { get; set; } = 1;
    [JsonPropertyName("magnetRange")] public double MagnetRange { get; set; } = 110;
    [JsonPropertyName("resetMagnetRange")] public double ResetMagnetRange { get; set; } = 80;
    [JsonPropertyName("explosionRadius")] public double ExplosionRadius { get; set; } = 0;
}

public class BulletDefaults
{
    [JsonPropertyName("radius")] public double Radius { get; set; } = 4.5;
    [JsonPropertyName("life")] public int Life { get; set; } = 90;
    [JsonPropertyName("spreadAngle")] public double SpreadAngle { get; set; } = 0.12;
    [JsonPropertyName("spawnOffset")] public double SpawnOffset { get; set; } = 6;
}

public class GemDefaults
{
    [JsonPropertyName("radius")] public double Radius { get; set; } = 6;
    [JsonPropertyName("magnetSpeed")] public double MagnetSpeed { get; set; } = 6.5;
    [JsonPropertyName("pickupPadding")] public double PickupPadding { get; set; } = 4;
}

public class EnemyConfig
{
    [JsonPropertyName("type")] public string Type { get; set; } = "standard";
    [JsonPropertyName("minStage")] public int MinStage { get; set; } = 1;
    [JsonPropertyName("spawnThreshold")] public double SpawnThreshold { get; set; } = 1.0;
    [JsonPropertyName("radius")] public double Radius { get; set; } = 15;
    [JsonPropertyName("baseSpeedMin")] public double BaseSpeedMin { get; set; } = 1.8;
    [JsonPropertyName("baseSpeedMax")] public double BaseSpeedMax { get; set; } = 2.4;
    [JsonPropertyName("stageSpeedScale")] public double StageSpeedScale { get; set; } = 0.04;
    [JsonPropertyName("baseHp")] public double BaseHp { get; set; } = 38;
    [JsonPropertyName("baseDamage")] public double BaseDamage { get; set; } = 12;
    [JsonPropertyName("stageDamageStep")] public int StageDamageStep { get; set; } = 1;
    [JsonPropertyName("baseGold")] public int BaseGold { get; set; } = 8;
    [JsonPropertyName("stageGoldStep")] public int StageGoldStep { get; set; } = 2;
    [JsonPropertyName("color")] public string Color { get; set; } = "#ff2a6d";
}

public class UpgradeConfig
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    [JsonPropertyName("desc")] public string Desc { get; set; } = "";
    [JsonPropertyName("initialLevel")] public int InitialLevel { get; set; } = 1;
    [JsonPropertyName("maxLevel")] public int MaxLevel { get; set; } = 10;
    [JsonPropertyName("baseCost")] public int BaseCost { get; set; } = 40;
    [JsonPropertyName("costStep")] public int CostStep { get; set; } = 30;
    [JsonPropertyName("isConsumable")] public bool IsConsumable { get; set; } = false;
    [JsonPropertyName("effect")] public UpgradeEffect Effect { get; set; } = new();

    public int CurrentLevel { get; set; }

    public int GetCost()
    {
        int lv = IsConsumable ? CurrentLevel : CurrentLevel - 1;
        return BaseCost + lv * CostStep;
    }
}

public class UpgradeEffect
{
    [JsonPropertyName("stat")] public string Stat { get; set; } = "";
    [JsonPropertyName("operation")] public string Operation { get; set; } = "";
    [JsonPropertyName("value")] public double Value { get; set; }
    [JsonPropertyName("minLimit")] public int MinLimit { get; set; }
    [JsonPropertyName("heal")] public double Heal { get; set; }
    [JsonPropertyName("splashDamageRatio")] public double SplashDamageRatio { get; set; }
}

public class Bullet
{
    public double X { get; set; }
    public double Y { get; set; }
    public double Vx { get; set; }
    public double Vy { get; set; }
    public double Radius { get; set; }
    public int Damage { get; set; }
    public int Life { get; set; }
}

public class Enemy
{
    public string Type { get; set; } = "standard";
    public double X { get; set; }
    public double Y { get; set; }
    public double Radius { get; set; }
    public double Speed { get; set; }
    public double Hp { get; set; }
    public double MaxHp { get; set; }
    public double Damage { get; set; }
    public int Gold { get; set; }
}

public class Gem
{
    public double X { get; set; }
    public double Y { get; set; }
    public int Value { get; set; }
    public double Radius { get; set; }
}

public class Particle
{
    public double X { get; set; }
    public double Y { get; set; }
    public double Vx { get; set; }
    public double Vy { get; set; }
    public int Life { get; set; }
    public char Glyph { get; set; }
    public ConsoleColor Color { get; set; }
}

public class FloatingText
{
    public double X { get; set; }
    public double Y { get; set; }
    public string Text { get; set; } = "";
    public ConsoleColor Color { get; set; }
    public int Life { get; set; }
}
