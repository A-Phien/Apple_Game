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
    public int MaxMana => maxMana;
    public bool Ready => Mana >= cost && Time.time >= nextShotTime;

    public void AddMana(int amount)
    {
        if (game.Phase != RunPhase.BossFight || game.State != GameState.Running) return;
        Mana = Mathf.Clamp(Mana + amount, 0, maxMana);
    }

    void Update()
    {
        if (game.Phase != RunPhase.BossFight || game.State != GameState.Running) return;

        if (Ready && boss.HP > 0 && Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            Mana -= cost;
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
        Mana = 0;
        glow.SetActive(false);
        foreach (Transform shot in transform) Destroy(shot.gameObject);
    }
}
