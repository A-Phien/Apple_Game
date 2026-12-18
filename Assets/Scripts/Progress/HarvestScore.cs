using UnityEngine;

public class HarvestScore : MonoBehaviour
{
    [SerializeField] PlayerHealth health;
    [SerializeField] int score;
    [SerializeField] int combo;

    public int Score => score;
    public int Combo => combo;
    public bool IsAlive => health.HP > 0;

    public void Resolve(ItemData item, bool caught)
    {
        if (!IsAlive) return;

        // Chỉ phạt khi bỏ lỡ táo tốt trong lúc thu hoạch.
        if (!caught)
        {
            if (item.type == ItemType.Apple)
            {
                combo = 0;
                health.TakeDamage();
            }
            return;
        }

        switch (item.type)
        {
            case ItemType.Apple:
                combo++;
                score += Mathf.FloorToInt(item.points * ComboMultiplier());
                break;
            case ItemType.CorruptedApple:
                combo = 0;
                score = Mathf.Max(0, score + item.points);
                break;
            case ItemType.Bomb:
                combo = 0;
                health.TakeDamage();
                break;
            case ItemType.Heart:
                health.Heal();
                break;
        }
    }

    float ComboMultiplier()
    {
        if (combo >= 20) return 3f;
        if (combo >= 10) return 2f;
        if (combo >= 5) return 1.5f;
        return 1f;
    }
}
