using UnityEngine;

public class RootStrike : MonoBehaviour
{
    [SerializeField] GameObject warning;
    [SerializeField] GameObject roots;
    [SerializeField] BoxCollider2D hitbox;
    [SerializeField] HarvestScore harvest;
    [SerializeField] GameObject lightning;
    [SerializeField] SpriteRenderer rootArt;
    bool useLightning;
    bool hitPlayer;

    public void SetSeason(Season season)
    {
        useLightning = season == Season.Summer;
        rootArt.color = season == Season.Winter ? Color.cyan : Color.white;
    }

    public void Warn(float x)
    {
        transform.position = new Vector3(x, transform.position.y, 0);
        warning.SetActive(true);
    }

    public void Strike()
    {
        hitPlayer = false;
        warning.SetActive(false);
        roots.SetActive(!useLightning);
        lightning.SetActive(useLightning);
        hitbox.enabled = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Chỉ tính thân nhân vật. Ra rồi vào lại cũng chỉ trúng một lần.
        if (!hitbox.enabled || hitPlayer || other.gameObject.layer != LayerMask.NameToLayer("PlayerHurt")) return;
        hitPlayer = true;
        harvest.HitByHazard();
    }

    public void Hide()
    {
        hitbox.enabled = false;
        roots.SetActive(false);
        lightning.SetActive(false);
        warning.SetActive(false);
    }
}
