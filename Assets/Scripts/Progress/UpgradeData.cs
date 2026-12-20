using UnityEngine;

public enum UpgradeId { Basket, Speed, Dash, XP, Score, Mana, Power, DoubleStrike }
public enum Rarity { Common, Rare, Epic }
public enum Stat { BasketWidth, MoveSpeed, DashCooldown, XP, Score, Mana, ShotDamage }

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
    public string effect;
}
