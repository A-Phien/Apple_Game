using UnityEngine;

public class FallingItem : MonoBehaviour
{
    [SerializeField] SpriteRenderer image;
    [SerializeField] Rigidbody2D body;

    ItemData data;
    HarvestScore harvest;
    float speed;
    bool resolved;

    public bool IsLight => gameObject.activeSelf && data != null && data.type == ItemType.LightApple;

    public void Drop(ItemData item, Vector2 start, float fallSpeed, HarvestScore target)
    {
        data = item;
        image.sprite = item.sprite;
        speed = fallSpeed * item.speedMultiplier;
        harvest = target;
        resolved = false;
        transform.position = start;
        gameObject.SetActive(true);
    }

    void FixedUpdate()
    {
        if (!harvest.IsAlive)
        {
            gameObject.SetActive(false);
            return;
        }

        Vector2 next = harvest.Skills.NextPosition(data.type, body.position, speed);
        if (harvest.Wind != 0)
        {
            float drift = harvest.Wind * Time.fixedDeltaTime;
            if (harvest.Skills.SlowLeft > 0) drift *= .5f;
            // Giữ vật phẩm trong vùng người chơi có thể hứng.
            next.x = Mathf.Clamp(next.x + drift, -8.5f, 8.5f);
        }
        body.MovePosition(next);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        int layer = other.gameObject.layer;
        if (layer == LayerMask.NameToLayer("Catch"))
            Finish(true);
        else if (layer == LayerMask.NameToLayer("PlayerHurt") && data.type == ItemType.Bomb)
            Finish(true);
        else if (layer == LayerMask.NameToLayer("Despawn"))
            Finish(false);
    }

    void Finish(bool caught)
    {
        // Bom có thể chạm cả giỏ và thân trong cùng một bước vật lý.
        if (resolved) return;
        resolved = true;
        harvest.Resolve(data, caught);
        gameObject.SetActive(false);
    }
}
