using UnityEngine;

public class PurificationShot : MonoBehaviour
{
    [SerializeField] float speed = 16f;
    BossHealth target;
    int damage;
    int shotId;

    public void Launch(BossHealth boss, int power, int id)
    {
        target = boss;
        damage = power;
        shotId = id;
    }

    void Update()
    {
        if (Time.timeScale == 0) return;

        // Đạn bay thẳng đến mặt Boss, không va chạm với táo.
        Vector3 goal = target.hitPoint.position;
        transform.position = Vector3.MoveTowards(transform.position, goal, speed * Time.deltaTime);

        if (transform.position == goal)
        {
            target.TakeDamage(damage, shotId);
            Destroy(gameObject);
        }
    }
}
