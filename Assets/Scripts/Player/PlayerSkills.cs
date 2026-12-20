using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerSkills : MonoBehaviour
{
    [SerializeField] GameManager game;
    [SerializeField] UpgradeManager upgrades;
    [SerializeField] Transform basket;
    [SerializeField] float radius = 2.5f;
    [SerializeField] float pullSpeed = 8f;
    [SerializeField] float gravityCooldown = 12f;
    [SerializeField] float slowCooldown = 15f;

    float nextQ, nextE;
    float gravityEnd, slowEnd;

    // Time.time dừng khi tạm dừng hoặc đang chọn thẻ.
    public float QRemaining => Mathf.Max(0, nextQ - Time.time);
    public float ERemaining => Mathf.Max(0, nextE - Time.time);
    public float GravityLeft => Mathf.Max(0, gravityEnd - Time.time);
    public float SlowLeft => Mathf.Max(0, slowEnd - Time.time);
    public float Radius { get; private set; }
    public Vector2 Center => basket.position;

    public void ResetSkills()
    {
        nextQ = nextE = gravityEnd = slowEnd = 0;
    }

    void Update()
    {
        if (game.State != GameState.Running) return;
        if (game.Phase != RunPhase.Harvest && game.Phase != RunPhase.BossFight) return;
        Keyboard keys = Keyboard.current;
        if (keys == null) return;

        if (keys.qKey.wasPressedThisFrame && QRemaining == 0)
        {
            StartGravity(3 + upgrades.Bonus(Stat.GravityDuration));
            nextQ = Time.time + Mathf.Max(1, gravityCooldown * upgrades.Percent(Stat.GravityCooldown) / 100f);
        }

        if (keys.eKey.wasPressedThisFrame && ERemaining == 0)
        {
            StartSlow(3 + upgrades.Bonus(Stat.SlowDuration));
            nextE = Time.time + Mathf.Max(1, slowCooldown * upgrades.Percent(Stat.SlowCooldown) / 100f);
        }
    }

    // Vật phẩm dùng chung hiệu ứng với kỹ năng, giữ mốc kết thúc xa hơn.
    public void StartGravity(float seconds)
    {
        Radius = radius * upgrades.Percent(Stat.GravityRadius) / 100f;
        gravityEnd = Mathf.Max(gravityEnd, Time.time + seconds);
    }

    public void StartSlow(float seconds)
    {
        slowEnd = Mathf.Max(slowEnd, Time.time + seconds);
    }

    public Vector2 NextPosition(ItemType type, Vector2 position, float speed)
    {
        float dt = Time.fixedDeltaTime;
        if (SlowLeft > 0) dt *= .5f;

        // Chỉ táo tốt trong vòng tròn mới đổi hướng về giỏ.
        if (type == ItemType.Apple && GravityLeft > 0 && Vector2.Distance(position, Center) <= Radius)
            return Vector2.MoveTowards(position, Center, pullSpeed * dt);

        return position + Vector2.down * speed * dt;
    }
}
