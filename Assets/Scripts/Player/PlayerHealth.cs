using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] int maxHP = 3;
    [SerializeField] float invincibleTime = 1f;
    [SerializeField] SpriteRenderer character;
    [SerializeField] int currentHP;

    public int HP => currentHP;
    public int MaxHP => maxHP;
    public bool HasShield { get; private set; }
    float nextDamageTime;

    public void IncreaseMaxHP()
    {
        if (maxHP >= 5) return;
        maxHP++;
        Heal();
    }

    public void GiveShield()
    {
        HasShield = true;
    }

    void Awake()
    {
        currentHP = maxHP;
    }

    public void TakeDamage()
    {
        // Không trừ máu liên tục khi nhiều vật chạm cùng lúc.
        if (currentHP == 0 || Time.time < nextDamageTime) return;

        nextDamageTime = Time.time + invincibleTime;
        if (HasShield)
        {
            HasShield = false;
            return;
        }

        currentHP--;
        character.color = Color.red;
        Invoke(nameof(ResetColor), invincibleTime);
    }

    public void ClearDamageFlash()
    {
        CancelInvoke(nameof(ResetColor));
        nextDamageTime = 0;
        ResetColor();
    }

    void ResetColor()
    {
        character.color = Color.white;
    }

    public void Heal()
    {
        if (currentHP > 0 && currentHP < maxHP) currentHP++;
    }

#if UNITY_EDITOR
    [ContextMenu("Test Damage")]
    void TestDamage()
    {
        if (Application.isPlaying) TakeDamage();
    }
#endif
}
