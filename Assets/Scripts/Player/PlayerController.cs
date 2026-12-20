using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(PlayerHealth))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] float moveSpeed = 7f;
    [SerializeField] float halfWidth = 0.96f; // Tính cả phần giỏ nhô ra.

    [Header("Dash")]
    [SerializeField] float dashDistance = 3f;
    [SerializeField, Min(0.01f)] float dashDuration = 0.18f;
    [SerializeField] float dashCooldown = 3f;

    Rigidbody2D body;
    PlayerHealth health;
    Camera mainCamera;
    int direction;
    int facing = 1;
    float dashTimeLeft;
    float dashSpeed;
    public float Distance { get; private set; }
    float nextDashTime;

    public float DashRemaining => Mathf.Max(0, nextDashTime - Time.time);

    public float Speed { get; private set; }
    public float Cooldown { get; private set; }
    float extraWidth;

    public void ApplyUpgrades(UpgradeManager upgrades)
    {
        Distance = Mathf.Min(5f, dashDistance * upgrades.Percent(Stat.DashDistance) / 100f);
        Speed = Mathf.Min(12f, moveSpeed * upgrades.Percent(Stat.MoveSpeed) / 100f);
        Cooldown = Mathf.Max(1f, dashCooldown * upgrades.Percent(Stat.DashCooldown) / 100f);

        // Phóng to cả hình giỏ và vùng hứng. Chừa thêm chỗ ở mép màn hình.
        Transform basket = transform.Find("Basket");
        float scale = Mathf.Min(1.6f, upgrades.Percent(Stat.BasketWidth) / 100f);
        basket.localScale = new Vector3(scale, 1, 1);
        extraWidth = basket.GetComponent<BoxCollider2D>().size.x * (scale - 1) / 2;
    }

    SeasonData season;
    float velocity;
    bool canMove = true;

    public void StartSeason(SeasonData data)
    {
        season = data;
        canMove = true;
    }

    public void FinishSeason()
    {
        canMove = false;
        direction = 0;
        velocity = dashTimeLeft = nextDashTime = 0;
        health.ClearDamageFlash();
    }

    void Awake()
    {
        Distance = dashDistance;
        Speed = moveSpeed;
        Cooldown = dashCooldown;
        body = GetComponent<Rigidbody2D>();
        health = GetComponent<PlayerHealth>();
        mainCamera = Camera.main;
    }

    void Update()
    {
        // Giữ nguyên hướng khi đang lướt.
        if (!canMove || dashTimeLeft > 0 || Time.timeScale == 0 || health.HP == 0) return;

        direction = 0;
        Keyboard keys = Keyboard.current;
        if (keys == null) return;

        if (keys.aKey.isPressed || keys.leftArrowKey.isPressed) direction--;
        if (keys.dKey.isPressed || keys.rightArrowKey.isPressed) direction++;

        // Lật cả người và giỏ cùng lúc.
        if (direction != 0)
        {
            facing = direction;
            transform.localScale = new Vector3(facing, 1, 1);
        }

        if (keys.spaceKey.wasPressedThisFrame && Time.time >= nextDashTime)
        {
            dashSpeed = Distance / dashDuration;
            dashTimeLeft = dashDuration;
            nextDashTime = Time.time + Cooldown;
        }
    }

    void FixedUpdate()
    {
        if (!canMove || health.HP == 0) return;

        float target = direction * Speed;
        if (season.season == Season.Winter)
        {
            // Trên băng, tốc độ thay đổi từ từ kể cả khi nhả phím.
            float rate = direction == 0 ? season.braking : season.acceleration;
            velocity = Mathf.MoveTowards(velocity, target, rate * Time.fixedDeltaTime);
        }
        else velocity = target;

        float step = velocity * Time.fixedDeltaTime;
        if (dashTimeLeft > 0)
        {
            // Bước cuối chỉ dùng thời gian còn lại để không lướt quá xa.
            float dt = Mathf.Min(Time.fixedDeltaTime, dashTimeLeft);
            step = facing * dashSpeed * dt;
            dashTimeLeft -= dt;
            if (dashTimeLeft < 0.00001f) dashTimeLeft = 0;
        }

        // Giữ người và giỏ trong hai mép camera, chỉ thay đổi X.
        float limit = mainCamera.orthographicSize * mainCamera.aspect - halfWidth - extraWidth;
        float center = mainCamera.transform.position.x;
        Vector2 position = body.position;
        position.x = Mathf.Clamp(position.x + step, center - limit, center + limit);
        if (Mathf.Abs(position.x - center) >= limit) velocity = 0;
        body.MovePosition(position);
    }
}
