using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public enum RunPhase { Harvest, BossIntro, BossFight, SeasonClear, Victory, GameOver }
public enum GameState { Running, Paused, SelectingUpgrade, Ended }

[DefaultExecutionOrder(-100)]
public class GameManager : MonoBehaviour
{
    [SerializeField] ItemSpawner spawner;
    [SerializeField] HarvestScore harvest;
    [SerializeField] HarvestHUD hud;
    [SerializeField, Min(1)] float harvestDuration = 60f;
    [SerializeField, Min(0)] float finishDelay = 3f;

    [Header("Level")]
    [SerializeField] XPManager xp;
    [SerializeField] UpgradeManager upgrades;
    [SerializeField] UpgradePanel panel;

    [Header("Boss")]
    [SerializeField] BossHealth boss;
    [SerializeField] BossController attacks;
    [SerializeField] ManaManager mana;
    [SerializeField] GameObject orchard;
    [SerializeField] SeasonManager seasons;
    [SerializeField] WeatherController weather;
    [SerializeField] float introDuration = 2f;
    [SerializeField] int bossReward = 500;

    public RunPhase Phase { get; private set; } = RunPhase.Harvest;
    public GameState State { get; private set; }
    public float TimeLeft { get; private set; }
    float waitTime;
    bool restarting;
    int bossesDefeated;
    string runId;

    void Awake()
    {
        Time.timeScale = 1;
        State = GameState.Running;
    }

    void Start()
    {
        runId = System.Guid.NewGuid().ToString();
        upgrades.ApplyEquipment();
        BeginSeason(0);
    }

    void BeginSeason(int index)
    {
        Phase = RunPhase.Harvest;
        waitTime = 0;
        TimeLeft = harvestDuration;
        orchard.SetActive(true);
        seasons.Begin(index);
        harvest.Skills.ResetSkills();
    }

    void Update()
    {
        if (State == GameState.Ended || restarting) return;

        // Ưu tiên thua nếu hết máu đúng lúc hết giờ.
        if (!harvest.IsAlive)
        {
            EndRun(false);
            return;
        }

        if (Phase == RunPhase.SeasonClear)
        {
            waitTime += Time.deltaTime;
            if (waitTime >= 2)
            {
                if (seasons.IsLast) EndRun(true);
                else BeginSeason(seasons.Index + 1);
            }
            return;
        }

        if (State == GameState.SelectingUpgrade || xp.PendingChoices > 0) return;

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (State == GameState.Paused && hud.CloseSubmenu()) return;
            TogglePause();
            return;
        }

        if (State == GameState.Paused) return;

        if (Phase == RunPhase.BossFight) return;
        if (Phase == RunPhase.BossIntro)
        {
            waitTime += Time.deltaTime;
            if (waitTime >= introDuration)
            {
                Phase = RunPhase.BossFight;
                weather.Begin(seasons.Current);
                spawner.StartBoss(boss.spawnPoints);
                attacks.StartAttacks();
            }
            return;
        }

        if (TimeLeft > 0)
        {
            TimeLeft = Mathf.Max(0, TimeLeft - Time.deltaTime);
            if (TimeLeft == 0) weather.StopWeather();
        }
        if (TimeLeft > 0) return;

        // Hết giờ chỉ ngừng sinh mới. Táo trên màn hình vẫn rơi tối đa 3 giây.
        spawner.enabled = false;
        waitTime += Time.deltaTime;
        if (!HasFallingItems() || waitTime >= finishDelay)
            ShowBoss();
    }

    void ShowBoss()
    {
        Phase = RunPhase.BossIntro;
        waitTime = 0;
        ClearItems();
        orchard.SetActive(false);
        seasons.ShowBossSky();
        boss.Prepare(seasons.Current);
        attacks.ResetPhase();
        boss.gameObject.SetActive(true);
        mana.Clear();
    }

    // Kiểm tra sau khi đạn di chuyển, không đợi thêm một bước vật lý.
    void LateUpdate()
    {
        if (State != GameState.Running || restarting) return;
        if (!harvest.IsAlive) EndRun(false);
        else if (Phase == RunPhase.SeasonClear) return;
        else if (Phase == RunPhase.BossFight && boss.HP == 0) CompleteSeason();
        else if (xp.PendingChoices > 0) ShowNextChoice();
    }

    void ShowNextChoice()
    {
        while (xp.PendingChoices > 0)
        {
            upgrades.Draw();
            if (upgrades.choices.Count > 0)
            {
                State = GameState.SelectingUpgrade;
                Time.timeScale = 0;
                spawner.enabled = false;
                panel.Show(xp.Level - xp.PendingChoices + 1);
                return;
            }

            harvest.RewardInsteadOfCard();
            xp.FinishChoice();
        }

        panel.gameObject.SetActive(false);
        State = GameState.Running;
        Time.timeScale = 1;
        spawner.enabled = TimeLeft > 0 || Phase == RunPhase.BossFight;
    }

    public void Choose(int index)
    {
        if (State != GameState.SelectingUpgrade) return;
        upgrades.Apply(index);
        xp.FinishChoice();
        ShowNextChoice();
    }

    bool HasFallingItems()
    {
        foreach (Transform item in spawner.transform)
            if (item.gameObject.activeSelf) return true;
        return false;
    }

    public void TogglePause()
    {
        if (Phase == RunPhase.SeasonClear) return;
        if (State == GameState.Ended || restarting) return;

        if (State == GameState.SelectingUpgrade || xp.PendingChoices > 0) return;
        bool pause = State == GameState.Running;
        State = pause ? GameState.Paused : GameState.Running;
        Time.timeScale = pause ? 0 : 1;
        spawner.enabled = !pause && (TimeLeft > 0 || Phase == RunPhase.BossFight);
        hud.ShowPause(pause);
    }

    void ClearItems()
    {
        spawner.enabled = false;
        foreach (Transform item in spawner.transform)
            item.gameObject.SetActive(false);
    }

    void StopGameplay()
    {
        attacks.StopAttacks();
        weather.StopWeather();
        ClearItems();
        mana.Clear();
        harvest.Skills.ResetSkills();
    }

    void CompleteSeason()
    {
        Phase = RunPhase.SeasonClear;
        waitTime = 0;
        StopGameplay();
        boss.gameObject.SetActive(false);
        bossesDefeated++;
        int reward = bossReward * (seasons.Index + 1);
        harvest.RewardBoss(reward);
        seasons.ShowClear(reward);
    }

    void EndRun(bool survived)
    {
        if (State == GameState.Ended) return;
        State = GameState.Ended;
        if (!survived) StopGameplay();
        seasons.HideClear();
        Phase = survived ? RunPhase.Victory : RunPhase.GameOver;

        Time.timeScale = 0;
        bool saved = SaveManager.FinishRun(runId, harvest.Score, xp.Level, bossesDefeated, survived);
        hud.ShowResult(survived, bossesDefeated, saved);
    }

#if UNITY_EDITOR
    [ContextMenu("Test Finish Harvest")]
    void FinishHarvest()
    {
        if (!Application.isPlaying || Phase != RunPhase.Harvest || State != GameState.Running) return;
        TimeLeft = 0;
        weather.StopWeather();
        ShowBoss();
    }
#endif

    public void Home()
    {
        if (restarting) return;
        restarting = true;
        Time.timeScale = 1;
        SceneManager.LoadScene("MainMenu");
    }

    public void Restart()
    {
        if (restarting) return;
        restarting = true;
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
