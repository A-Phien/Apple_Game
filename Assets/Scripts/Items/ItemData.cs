using UnityEngine;

public enum ItemType { Apple, CorruptedApple, Bomb, Heart, Slow, Magnet, LightApple }

[CreateAssetMenu(menuName = "Apple Harvest/Item")]
public class ItemData : ScriptableObject
{
    public ItemType type;
    public Sprite sprite;
    [Min(0)] public int weight;
    [Min(0)] public int bossWeight;
    [Min(0.1f)] public float speedMultiplier = 1f;
    public int points;
    public int xp;
    public int mana;
}
