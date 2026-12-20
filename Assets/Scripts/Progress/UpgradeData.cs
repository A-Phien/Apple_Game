using UnityEngine;

public enum UpgradeId { Basket, Speed, Dash, XP, Score, Mana, Power, DoubleStrike,
    LongDash, Reach, LongPull, LongSlow, Reserve, Economy, Heal, Vitality,
    Vortex, TimeStop, Shield, Radiance }
public enum Rarity { Common, Rare, Epic }
public enum Stat { BasketWidth, MoveSpeed, DashCooldown, XP, Score, Mana, ShotDamage,
    DashDistance, GravityRadius, GravityDuration, SlowDuration, ManaCap, ShotCost,
    Heal, MaxHP, GravityCooldown, SlowCooldown, Shield, LightPower }

[CreateAssetMenu(menuName = "Apple Harvest/Upgrade")]
public class UpgradeData : ScriptableObject
{
    public UpgradeId id;
    public string title;
    public Sprite icon;
    public Rarity rarity;
    [Min(1)] public int maxRank = 3;
    public Stat stat;
    public int percent;
    public int amount;
    public string effect;
}
