using UnityEngine;
using TMPro;

public class SeasonManager : MonoBehaviour
{
    [SerializeField] SeasonData[] seasons;
    [SerializeField] SpriteRenderer sky;
    [SerializeField] SpriteRenderer[] trees;
    [SerializeField] ItemSpawner spawner;
    [SerializeField] PlayerController player;
    [SerializeField] WeatherController weather;
    [SerializeField] TMP_Text seasonLabel;
    [SerializeField] TMP_Text pauseLabel;
    [SerializeField] TMP_Text introTitle;
    [SerializeField] TMP_Text clearTitle;
    [SerializeField] GameObject clearPanel;

    public int Index { get; private set; }
    public SeasonData Current => seasons[Index];
    public bool IsLast => Index == seasons.Length - 1;

    public void Begin(int index)
    {
        Index = index;
        clearPanel.SetActive(false);
        seasonLabel.text = Current.title;
        pauseLabel.text = Current.title;
        introTitle.text = Current.boss.title + " thức tỉnh!";

        sky.color = Color.white;
        SetArt(sky, Current.background, 17.79f, 10.01f);
        foreach (SpriteRenderer tree in trees)
        {
            bool center = Mathf.Abs(tree.transform.position.x) < .1f;
            SetArt(tree, Current.tree, center ? 6.35f : 6.1f, center ? 7.65f : 7.27f);
        }

        spawner.StartHarvest(Current);
        player.StartSeason(Current);
        weather.Begin(Current);
    }

    // Đổi hình mà không thay đổi vị trí các điểm sinh táo.
    public static void SetArt(SpriteRenderer target, Sprite sprite, float width, float height)
    {
        target.sprite = sprite;
        Vector2 size = sprite.bounds.size;
        target.transform.localScale = new Vector3(width / size.x, height / size.y, 1);
    }

    public void ShowBossSky()
    {
        sky.color = Current.bossSky;
    }

    public void ShowClear(int reward)
    {
        player.FinishSeason();
        clearTitle.text = $"Vượt qua {Current.title}   +{reward} điểm";
        clearPanel.SetActive(true);
    }

    public void HideClear()
    {
        clearPanel.SetActive(false);
    }
}
