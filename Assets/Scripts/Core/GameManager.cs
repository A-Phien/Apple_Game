using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public enum GameState { Running, Paused, Ended }

[DefaultExecutionOrder(-100)]
public class GameManager : MonoBehaviour
{
    [SerializeField] ItemSpawner spawner;
    [SerializeField] HarvestScore harvest;
    [SerializeField] HarvestHUD hud;
    [SerializeField, Min(1)] float harvestDuration = 60f;
    [SerializeField, Min(0)] float finishDelay = 3f;

    public GameState State { get; private set; }
    public float TimeLeft { get; private set; }
    float waitTime;
    bool restarting;

    void Awake()
    {
        Time.timeScale = 1;
        State = GameState.Running;
        TimeLeft = harvestDuration;
    }

    void Update()
    {
        if (State == GameState.Ended || restarting) return;

        // Ưu tiên thua nếu hết máu đúng lúc hết giờ.
        if (!harvest.IsAlive)
        {
            EndHarvest(false);
            return;
        }

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            TogglePause();
            return;
        }

        if (State == GameState.Paused) return;

        TimeLeft = Mathf.Max(0, TimeLeft - Time.deltaTime);
        if (TimeLeft > 0) return;

        // Hết giờ chỉ ngừng sinh mới. Táo trên màn hình vẫn rơi tối đa 3 giây.
        spawner.enabled = false;
        waitTime += Time.deltaTime;
        if (!HasFallingItems() || waitTime >= finishDelay)
            EndHarvest(true);
    }

    bool HasFallingItems()
    {
        foreach (Transform item in spawner.transform)
            if (item.gameObject.activeSelf) return true;
        return false;
    }

    public void TogglePause()
    {
        if (State == GameState.Ended || restarting) return;

        bool pause = State == GameState.Running;
        State = pause ? GameState.Paused : GameState.Running;
        Time.timeScale = pause ? 0 : 1;
        spawner.enabled = !pause && TimeLeft > 0;
        hud.ShowPause(pause);
    }

    void EndHarvest(bool survived)
    {
        State = GameState.Ended;
        spawner.enabled = false;
        foreach (Transform item in spawner.transform)
            item.gameObject.SetActive(false);

        Time.timeScale = 0;
        hud.ShowResult(survived);
    }

    public void Restart()
    {
        if (restarting) return;
        restarting = true;
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
