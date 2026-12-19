using UnityEngine;
using System.Collections.Generic;

public class BossHealth : MonoBehaviour
{
    [SerializeField, Min(1)] int maxHP = 1000;
    [SerializeField] SpriteRenderer tree;
    public Transform hitPoint;
    public Transform[] spawnPoints;

    readonly HashSet<int> hits = new HashSet<int>();

    public int HP { get; private set; }
    public int MaxHP => maxHP;

    void Awake()
    {
        HP = maxHP;
    }

    public void TakeDamage(int damage, int shotId)
    {
        // Mỗi mã đạn chỉ được tính một lần.
        if (HP == 0 || !hits.Add(shotId)) return;

        HP = Mathf.Max(0, HP - damage);
        tree.color = new Color(1f, .45f, .45f);
        Invoke(nameof(ResetColor), .15f);
    }

    void ResetColor()
    {
        tree.color = Color.white;
    }
}
