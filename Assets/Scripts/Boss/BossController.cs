using System.Collections;
using UnityEngine;

public class BossController : MonoBehaviour
{
    [SerializeField] BossHealth boss;
    [SerializeField] ItemSpawner spawner;
    [SerializeField] Transform player;
    [SerializeField] RootStrike root;
    [SerializeField] GameObject purpleLight;
    [SerializeField] GameObject rainNotice;
    [SerializeField] GameObject rootNotice;

    [Header("Apple Rain")]
    [SerializeField] ItemData bomb;
    [SerializeField] ItemData badApple;
    [SerializeField] float rainWarning = 0.65f;
    [SerializeField] float rainDuration = 3f;

    [Header("Root Strike")]
    [SerializeField] float rootWarning = 1f;
    [SerializeField] float rootDuration = 0.45f;

    [Header("Bão và khiên")]
    [SerializeField] ItemData lightApple;
    [SerializeField] float stormWarning = .8f;
    [SerializeField] float stormDuration = 4f;
    [SerializeField] float shieldWarning = 1f;
    [SerializeField] float lightInterval = 1.2f;

    public BossPhase Phase { get; private set; }
    public string Notice { get; private set; }
    public float Wind { get; private set; }
    bool usedShield;
    int nextAttack;

    public void ResetPhase()
    {
        usedShield = false;
        nextAttack = 0;
        Phase = BossPhase.Calm;
    }

    public void StartAttacks()
    {
        StartCoroutine(AttackLoop());
    }

    IEnumerator AttackLoop()
    {
        while (boss.HP > 0)
        {
            // Trong lúc nghỉ, kiểm tra lại máu trước khi chọn đòn tiếp theo.
            float start = Time.time;
            while (Time.time - start < RestTime()) yield return null;

            if (boss.HP == 0) yield break;
            BossPhase newPhase = boss.PhaseByHP();
            if (newPhase != Phase) nextAttack = 0;
            Phase = newPhase;

            // Chờ đòn trước kết thúc. Khiên chỉ xuất hiện một lần trong trận.
            if (Phase == BossPhase.Enraged && !usedShield)
            {
                usedShield = true;
                yield return DarkShield();
                continue;
            }

            BossAttack attack = ChooseAttack();
            if (attack == BossAttack.Rain) yield return AppleRain();
            else if (attack == BossAttack.Root) yield return RootAttack();
            else yield return MagicStorm();
        }
    }

    float RestTime()
    {
        BossPhase phase = boss.PhaseByHP();
        if (phase == BossPhase.Enraged) return 2.5f;
        if (phase == BossPhase.Angry) return 3f;
        return 4f;
    }

    BossAttack ChooseAttack()
    {
        BossAttack[] pattern = boss.data.calm;
        if (Phase == BossPhase.Angry) pattern = boss.data.angry;
        if (Phase == BossPhase.Enraged) pattern = boss.data.enraged;

        BossAttack attack = pattern[nextAttack];
        nextAttack = (nextAttack + 1) % pattern.Length;
        return attack;
    }

    IEnumerator MagicStorm()
    {
        // Chốt hướng từ lúc cảnh báo và giữ nguyên suốt cơn bão.
        bool right = Random.value < .5f;
        string direction = right ? "sang phải  >>" : "<<  sang trái";
        Notice = "Sắp có bão   " + direction;
        yield return new WaitForSeconds(stormWarning);

        Notice = "Gió thổi   " + direction;
        Wind = right ? boss.data.windSpeed : -boss.data.windSpeed;
        yield return new WaitForSeconds(stormDuration);
        Wind = 0;
        Notice = "";
    }

    IEnumerator DarkShield()
    {
        Notice = "Boss sắp bật khiên!";
        yield return new WaitForSeconds(shieldWarning);
        Notice = "";
        if (boss.HP == 0) yield break;
        boss.StartShield();

        float nextDrop = Time.time;
        while (boss.Shielded)
        {
            if (Time.time >= nextDrop)
            {
                spawner.DropLightApple(lightApple);
                nextDrop = Time.time + lightInterval;
            }
            yield return null;
        }
        spawner.ClearLightApples();
    }

    IEnumerator AppleRain()
    {
        purpleLight.SetActive(true);
        rainNotice.SetActive(true);
        yield return new WaitForSeconds(rainWarning);

        // Thả lần lượt từ các điểm khác nhau. Táo thường vẫn rơi.
        int count = Random.Range(5, 8) + boss.data.extraRain;
        int start = Random.Range(0, boss.spawnPoints.Length);
        float startTime = Time.time;
        for (int i = 0; i < count; i++)
        {
            int index = (start + i * 3) % boss.spawnPoints.Length;
            ItemData item = i % 2 == 0 ? bomb : badApple;
            spawner.DropAt(item, boss.spawnPoints[index]);
            // Tính từ đầu đợt mưa để không cộng dồn sai số mỗi lần chờ.
            float nextTime = startTime + rainDuration * (i + 1) / count;
            while (Time.time < nextTime) yield return null;
        }
        purpleLight.SetActive(false);
        rainNotice.SetActive(false);
    }

    IEnumerator RootAttack()
    {
        // Chốt vị trí một lần để người chơi có thể chạy ra ngoài.
        root.Warn(player.position.x);
        rootNotice.SetActive(true);
        yield return new WaitForSeconds(rootWarning);

        rootNotice.SetActive(false);
        root.Strike();
        yield return new WaitForSeconds(rootDuration);
        root.Hide();
    }

    public void StopAttacks()
    {
        StopAllCoroutines();
        Wind = 0;
        Notice = "";
        boss.RemoveShield();
        purpleLight.SetActive(false);
        rainNotice.SetActive(false);
        rootNotice.SetActive(false);
        root.Hide();
    }
}
