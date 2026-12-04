using System.Numerics;
namespace AshenDuel.Combat;
public sealed class Fighter
{
    public Vector2 Position;
    public int Hp;
    public int MaxHp { get; }
    public Fighter(Vector2 position,int hp) { Position=position; Hp=MaxHp=hp; }
    public void Damage(int amount) => Hp=Math.Max(0,Hp-amount);
}
public enum BossState { Approach, Windup, Strike, Recovery }
public enum BossMove { Sweep, Thrust, Slam }
