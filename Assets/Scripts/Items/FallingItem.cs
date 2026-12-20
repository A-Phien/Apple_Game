using UnityEngine;

public class FallingItem : MonoBehaviour
{
    [SerializeField] SpriteRenderer image;
    [SerializeField] Rigidbody2D body;

    ItemData data;
    HarvestScore harvest;
    float speed;
    bool resolved;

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

        body.MovePosition(harvest.Skills.NextPosition(data.type, body.position, speed));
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
