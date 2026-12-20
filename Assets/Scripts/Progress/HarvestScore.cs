using UnityEngine;

public class HarvestScore : MonoBehaviour
{
    [SerializeField] PlayerHealth health;
    [SerializeField] GameManager game;
    [SerializeField] ManaManager mana;
    [SerializeField] XPManager xp;
    [SerializeField] UpgradeManager upgrades;
    [SerializeField] int score;
    [SerializeField] int combo;

    [SerializeField] PlayerSkills skills;
    [SerializeField] BossHealth boss;
    [SerializeField] BossController attacks;
    [SerializeField] WeatherController weather;
    public float Wind => attacks.Wind != 0 ? attacks.Wind : weather.Wind;
    public PlayerSkills Skills => skills;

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

        if (fighting)
        {
            int amount = item.mana;
            if (item.type == ItemType.Apple) amount = amount * upgrades.Percent(Stat.Mana) / 100;
            mana.AddMana(amount);
        }

        switch (item.type)
        {
            case ItemType.Apple:
                combo++;
                // Chỉ làm tròn sau khi đã nhân cả combo và thưởng điểm.
                score += Mathf.FloorToInt(item.points * ComboMultiplier() * upgrades.Percent(Stat.Score) / 100f);
                xp.AddXP(item.xp * upgrades.Percent(Stat.XP) / 100);
                break;
            case ItemType.LightApple:
                // Táo ánh sáng có điểm và XP riêng, không nạp mana.
                if (!fighting || !boss.Shielded) return;
                score += item.points;
                xp.AddXP(item.xp);
                boss.AddLight(upgrades.LightPower);
                break;
            case ItemType.CorruptedApple:
                combo = 0;
                score = Mathf.Max(0, score + item.points);
                break;
            case ItemType.Bomb:
                HitByHazard();
                break;
            case ItemType.Magnet:
                Skills.StartGravity(5);
                break;
            case ItemType.Slow:
                Skills.StartSlow(5);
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

    public void RewardInsteadOfCard()
    {
        score += 100;
    }

    public void RewardBoss(int points)
    {
        score += points;
        health.Heal();
        if (upgrades.Bonus(Stat.Shield) > 0) health.GiveShield();
    }

    float ComboMultiplier()
    {
        if (combo >= 20) return 3f;
        if (combo >= 10) return 2f;
        if (combo >= 5) return 1.5f;
        return 1f;
    }
}
