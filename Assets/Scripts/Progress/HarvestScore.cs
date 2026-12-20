using UnityEngine;

public class HarvestScore : MonoBehaviour
{
    [SerializeField] PlayerHealth health;
    [SerializeField] GameManager game;
    [SerializeField] ManaManager mana;
    [SerializeField] int score;
    [SerializeField] int combo;

    public int Score => score;
    public int Combo => combo;
    public bool IsAlive => health.HP > 0;

    public void Resolve(ItemData item, bool caught)
    {
        if (!IsAlive || game.State != GameState.Running) return;
        bool fighting = game.Phase == RunPhase.BossFight;

        // Chỉ phạt khi bỏ lỡ táo tốt trong lúc thu hoạch.
        if (!caught)
        {
            if (item.type == ItemType.Apple)
            {
                combo = 0;
                if (!fighting) health.TakeDamage();
            }
            return;
        }

        if (fighting) mana.AddMana(item.mana);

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
                HitByHazard();
                break;
            case ItemType.Heart:
                health.Heal();
                break;
        }
    }

    public void HitByHazard()
    {
        if (!IsAlive || game.State != GameState.Running) return;
        combo = 0;
        health.TakeDamage();
    }

    public void RewardBoss(int points)
    {
        score += points;
        health.Heal();
    }

    float ComboMultiplier()
    {
        if (combo >= 20) return 3f;
        if (combo >= 10) return 2f;
        if (combo >= 5) return 1.5f;
        return 1f;
    }
}
