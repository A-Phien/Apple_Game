using UnityEngine;
using UnityEngine.InputSystem;

public class ManaManager : MonoBehaviour
{
    [SerializeField] GameManager game;
    [SerializeField] UpgradeManager upgrades;
    [SerializeField] BossHealth boss;
    [SerializeField] Transform castPoint;
    [SerializeField] PurificationShot projectile;
    [SerializeField] GameObject glow;
    [SerializeField] int maxMana = 100;
    [SerializeField] int cost = 100;
    [SerializeField] int damage = 100;
    [SerializeField] float cooldown = .5f;

    float nextShotTime;
    int shotCount;

    public int Mana { get; private set; }
    public int MaxMana => Mathf.Min(150, maxMana + upgrades.Bonus(Stat.ManaCap));
    public int Cost => Mathf.Max(60, cost + upgrades.Bonus(Stat.ShotCost));
    public float Remaining => Mathf.Max(0, nextShotTime - Time.time);
    public bool Ready => !boss.Shielded && Mana >= Cost && Remaining == 0;

    public void AddMana(int amount)
    {
        if (game.Phase != RunPhase.BossFight || game.State != GameState.Running) return;
        Mana = Mathf.Clamp(Mana + amount, 0, MaxMana);
    }

    void Update()
    {
        if (game.Phase != RunPhase.BossFight || game.State != GameState.Running) return;

        if (Ready && boss.HP > 0 && Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            Mana -= Cost;
            nextShotTime = Time.time + cooldown;

            // Mỗi lần bắn tạo một đạn với sát thương riêng.
            var shot = Instantiate(projectile, castPoint.position, Quaternion.identity, transform);
            shotCount++;
            int power = Mathf.Min(300, damage * upgrades.Percent(Stat.ShotDamage) / 100);
            shot.Launch(boss, power, shotCount);
        }

        glow.SetActive(Ready);
    }

    public void Clear()
    {
        nextShotTime = 0;
        Mana = 0;
        glow.SetActive(false);
        foreach (Transform shot in transform) Destroy(shot.gameObject);
    }
}
