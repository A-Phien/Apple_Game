using UnityEngine;

public enum BossPhase { Calm, Angry, Enraged }
public enum BossAttack { Rain, Root, Storm }

[CreateAssetMenu(menuName = "Apple Harvest/Boss")]
public class BossData : ScriptableObject
{
    public string title;
    [Min(1)] public int maxHP = 1000;

    [Header("Thứ tự ra đòn")]
    public BossAttack[] calm;
    public BossAttack[] angry;
    public BossAttack[] enraged;

    [Header("Biến thể")]
    public float windSpeed = 1.2f;
    public int extraRain;
    public string rootName = "Rễ cây";
}
