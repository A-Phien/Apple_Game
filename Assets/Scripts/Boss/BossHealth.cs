using UnityEngine;
using System.Collections.Generic;

public class BossHealth : MonoBehaviour
{
    public BossData data;
    [SerializeField] SpriteRenderer tree;
    [SerializeField] GameObject shieldVisual;
    public Transform hitPoint;
    public Transform[] spawnPoints;

    readonly HashSet<int> hits = new HashSet<int>();

    public int HP { get; private set; }
    public int MaxHP => data.maxHP;
    public bool Shielded { get; private set; }
    public int LightPoints { get; private set; }
    public bool Blocked => Time.time < blockedUntil;
    float blockedUntil;

    void Awake()
    {
        HP = MaxHP;
    }

    public BossPhase PhaseByHP()
    {
        if (HP * 100 <= MaxHP * 40) return BossPhase.Enraged;
        if (HP * 100 <= MaxHP * 70) return BossPhase.Angry;
        return BossPhase.Calm;
    }

    public void StartShield()
    {
        LightPoints = 0;
        Shielded = true;
        shieldVisual.SetActive(true);
    }

    public void AddLight(int points)
    {
        if (!Shielded) return;
        LightPoints = Mathf.Min(3, LightPoints + points);
        if (LightPoints == 3) RemoveShield();
    }

    public void RemoveShield()
    {
        Shielded = false;
        shieldVisual.SetActive(false);
    }

    public void TakeDamage(int damage, int shotId)
    {
        // Kiểm tra khi đạn chạm Boss, kể cả khi đã bắn trước lúc có khiên.
        if (HP == 0 || !hits.Add(shotId)) return;
        if (Shielded)
        {
            blockedUntil = Time.time + .8f;
            return;
        }

        HP = Mathf.Max(0, HP - damage);
        tree.color = new Color(1f, .45f, .45f);
        Invoke(nameof(ResetColor), .15f);
    }


#if UNITY_EDITOR
    [ContextMenu("Test Boss 70%")]
    void TestAngry()
    {
        if (Application.isPlaying && !Shielded) HP = Mathf.Min(HP, MaxHP * 70 / 100);
    }

    [ContextMenu("Test Boss 40%")]
    void TestEnraged()
    {
        if (Application.isPlaying && !Shielded) HP = Mathf.Min(HP, MaxHP * 40 / 100);
    }
#endif

    void ResetColor()
    {
        tree.color = Color.white;
    }
}
