using UnityEngine;

public enum Season { Spring, Summer, Autumn, Winter }

[CreateAssetMenu(menuName = "Apple Harvest/Season")]
public class SeasonData : ScriptableObject
{
    public Season season;
    public string title;
    public Sprite background;
    public Sprite tree;
    public BossData boss;
    public Sprite bossTree;
    public Color bossSky = Color.white;

    [Header("Vật phẩm")]
    [Min(.1f)] public float harvestInterval;
    [Min(.1f)] public float bossInterval;
    public float fallMultiplier = 1;

    [Header("Thời tiết")]
    public float windSpeed = .35f;
    public float lightningInterval = 12;
    public float acceleration = 8;
    public float braking = 6;
}
