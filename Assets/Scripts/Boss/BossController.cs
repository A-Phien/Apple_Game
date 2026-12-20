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

    public void StartAttacks()
    {
        StartCoroutine(AttackLoop());
    }

    IEnumerator AttackLoop()
    {
        // Lần lượt từng đòn. Chỉ đổi nhịp khi đòn trước đã kết thúc.
        while (boss.HP > 0)
        {
            yield return new WaitForSeconds(RestTime());
            yield return AppleRain();
            yield return new WaitForSeconds(RestTime());
            yield return RootAttack();
        }
    }

    float RestTime()
    {
        float ratio = (float)boss.HP / boss.MaxHP;
        if (ratio <= 0.4f) return 2.5f;
        if (ratio <= 0.7f) return 3f;
        return 4f;
    }

    IEnumerator AppleRain()
    {
        purpleLight.SetActive(true);
        rainNotice.SetActive(true);
        yield return new WaitForSeconds(rainWarning);

        // Thả lần lượt từ các điểm khác nhau. Táo thường vẫn rơi.
        int count = Random.Range(5, 8);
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
        purpleLight.SetActive(false);
        rainNotice.SetActive(false);
        rootNotice.SetActive(false);
        root.Hide();
    }
}
