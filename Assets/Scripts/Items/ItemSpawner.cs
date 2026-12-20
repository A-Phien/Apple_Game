using UnityEngine;
using System.Collections.Generic;

public class ItemSpawner : MonoBehaviour
{
    [SerializeField] FallingItem prefab;
    [SerializeField] HarvestScore harvest;
    [SerializeField] ItemData[] items;
    [SerializeField] Transform[] spawnPoints;
    [SerializeField] bool powerUpsUnlocked; // Bật từ mùa hè.
    [SerializeField, Min(0.1f)] float interval = 1.4f;
    [SerializeField, Min(0.1f)] float fallSpeed = 2.5f;
    [SerializeField, Min(1)] int poolSize = 24;

    [SerializeField, Min(0)] float maxAppleGap = 5.2f;

    [SerializeField, Min(0.1f)] float bossInterval = 1f;
    bool bossFight;
    FallingItem[] pool;
    float timer;
    Transform lastApple;
    readonly List<Transform> choices = new List<Transform>();

    Transform[] orchardPoints;
    bool autumn;
    [SerializeField] ItemData gold;
    [SerializeField] ItemData red;
    [SerializeField] ItemData green;

    void Awake()
    {
        orchardPoints = spawnPoints;
    }

    public void StartHarvest(SeasonData data)
    {
        bossFight = false;
        spawnPoints = orchardPoints;
        interval = data.harvestInterval;
        bossInterval = data.bossInterval;
        fallSpeed = 2.5f * data.fallMultiplier;
        powerUpsUnlocked = data.season != Season.Spring;
        autumn = data.season == Season.Autumn;
        timer = 0;
        lastApple = null;
        enabled = true;
    }

    public void DropPair()
    {
        // Hai quả gần nhau để người chơi có cơ hội hứng cả hai.
        Transform first = PickPoint(red);
        DropAt(red, first);
        Transform second = first;
        foreach (Transform point in spawnPoints)
        {
            float gap = Mathf.Abs(point.position.x - first.position.x);
            if (gap > .5f && gap < 2.5f)
            {
                second = point;
                break;
            }
        }
        DropAt(green, second);
        lastApple = second;
    }

    void Start()
    {
        // Tạo sẵn một lần. Vật đã hứng hoặc rơi xuống đất sẽ được dùng lại.
        pool = new FallingItem[poolSize];
        for (int i = 0; i < pool.Length; i++)
        {
            pool[i] = Instantiate(prefab, transform);
            pool[i].gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (!harvest.IsAlive) return;
        timer += Time.deltaTime;
        if (timer < interval) return;

        timer -= interval;
        Spawn();
    }

    public void StartBoss(Transform[] points)
    {
        bossFight = true;
        spawnPoints = points;
        interval = bossInterval;
        timer = 0;
        lastApple = null;
        enabled = true;
    }

    void Spawn()
    {
        ItemData item = PickItem();
        if (item != null) DropAt(item, PickPoint(item));
    }

    public void DropAt(ItemData item, Transform point)
    {
        // Tránh thả bom chồng lên táo vừa xuất hiện ở cùng vị trí.
        if (bossFight && IsOccupied(point))
        {
            foreach (Transform other in spawnPoints)
            {
                if (IsOccupied(other)) continue;
                point = other;
                break;
            }
        }

        foreach (FallingItem drop in pool)
        {
            if (drop.gameObject.activeSelf) continue;

            drop.Drop(item, point.position, fallSpeed, harvest);
            return;
        }
    }

    public void DropLightApple(ItemData apple)
    {
        int count = 0;
        foreach (FallingItem drop in pool)
            if (drop.IsLight) count++;

        if (count < 2)
            DropAt(apple, spawnPoints[Random.Range(0, spawnPoints.Length)]);
    }

    public void ClearLightApples()
    {
        foreach (FallingItem drop in pool)
            if (drop.IsLight) drop.gameObject.SetActive(false);
    }

    bool IsOccupied(Transform point)
    {
        foreach (FallingItem drop in pool)
        {
            if (drop.gameObject.activeSelf && Vector2.Distance(drop.transform.position, point.position) < 0.8f)
                return true;
        }
        return false;
    }

    Transform PickPoint(ItemData item)
    {
        // Tránh thả hai táo tốt liên tiếp ở hai đầu màn hình.
        choices.Clear();
        foreach (Transform point in spawnPoints)
        {
            if (lastApple == null || item.type != ItemType.Apple ||
                Mathf.Abs(point.position.x - lastApple.position.x) <= maxAppleGap)
                choices.Add(point);
        }

        Transform chosen = choices[Random.Range(0, choices.Count)];
        lastApple = item.type == ItemType.Apple ? chosen : null;
        return chosen;
    }

    int Weight(ItemData item)
    {
        if (!powerUpsUnlocked && (item.type == ItemType.Slow || item.type == ItemType.Magnet))
            return 0;

        int weight = bossFight ? item.bossWeight : item.weight;
        // Nhân đôi mọi trọng số để biểu diễn chính xác 1,5 lần bằng số nguyên.
        if (autumn && item == gold) return weight * 3;
        return weight * 2;
    }

#if UNITY_EDITOR
    [ContextMenu("Test Magnet")]
    void TestMagnet() => TestDrop(ItemType.Magnet);

    [ContextMenu("Test Slow")]
    void TestSlow() => TestDrop(ItemType.Slow);

    void TestDrop(ItemType type)
    {
        if (!Application.isPlaying || !enabled || Time.timeScale == 0) return;
        foreach (ItemData item in items)
            if (item.type == type) DropAt(item, spawnPoints[spawnPoints.Length / 2]);
    }
#endif

    ItemData PickItem()
    {
        int total = 0;
        foreach (ItemData item in items) total += Weight(item);

        // Mỗi vật phẩm chiếm một đoạn số dài bằng trọng số của nó.
        int roll = Random.Range(0, total);
        foreach (ItemData item in items)
        {
            int weight = Weight(item);
            if (roll < weight) return item;
            roll -= weight;
        }
        return null;
    }
}
