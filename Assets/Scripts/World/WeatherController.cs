using UnityEngine;
using TMPro;

public class WeatherController : MonoBehaviour
{
    [SerializeField] GameManager game;
    [SerializeField] Transform player;
    [SerializeField] RootStrike hazard;
    [SerializeField] ItemSpawner spawner;
    [SerializeField] TMP_Text message;
    [SerializeField] GameObject banner;

    SeasonData data;
    float timer;
    bool warned;
    bool striking;
    public float Wind { get; private set; }

    public void Begin(SeasonData season)
    {
        StopWeather();
        data = season;
        hazard.SetSeason(data.season);
        if (data.season == Season.Spring) Wind = data.windSpeed;
        if (data.season == Season.Winter && game.Phase == RunPhase.Harvest) Show("Mặt băng trơn  -  Hãm sớm!");
    }

    void Show(string text)
    {
        message.text = text;
        banner.SetActive(true);
    }

    void Update()
    {
        if (game.State != GameState.Running) return;
        bool harvest = game.Phase == RunPhase.Harvest && game.TimeLeft > 0;
        if (!harvest && game.Phase != RunPhase.BossFight) return;

        timer += Time.deltaTime;
        if (data.season == Season.Spring) ChangeWind();
        if (!harvest) return;

        if (data.season == Season.Summer) Lightning();
        if (data.season == Season.Autumn && timer >= 10)
        {
            timer -= 10;
            spawner.DropPair();
        }
        if (data.season == Season.Winter && timer >= 3) banner.SetActive(false);
    }

    void ChangeWind()
    {
        if (timer >= 5 && !warned)
        {
            warned = true;
            Show(Wind > 0 ? "<<  Gió sắp thổi sang trái" : "Gió sắp thổi sang phải  >>");
        }
        if (timer >= 6)
        {
            timer -= 6;
            Wind = -Wind;
            warned = false;
            banner.SetActive(false);
        }
    }

    void Lightning()
    {
        // Chốt vị trí khi cảnh báo. Người chơi có thể chạy ra ngoài.
        if (!warned && game.TimeLeft > 1.2f && timer >= data.lightningInterval - 1.2f)
        {
            warned = true;
            hazard.Warn(player.position.x);
            Show("Sắp có sét!  Rời khỏi vùng đỏ");
        }
        if (warned && !striking && timer >= data.lightningInterval)
        {
            striking = true;
            hazard.Strike();
            banner.SetActive(false);
        }
        if (timer >= data.lightningInterval + .35f)
        {
            hazard.Hide();
            warned = striking = false;
            timer -= data.lightningInterval;
        }
    }

    public void StopWeather()
    {
        timer = Wind = 0;
        warned = striking = false;
        hazard.Hide();
        banner.SetActive(false);
    }
}
