using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject home, shop, records, settings;
    public TMP_Text coins, stats;
    bool loading;

    void Start()
    {
        Time.timeScale = 1;
        Back();
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame && !home.activeSelf)
            Back();
    }

    public void Back()
    {
        shop.SetActive(false);
        records.SetActive(false);
        settings.SetActive(false);
        home.SetActive(true);
        coins.text = SaveManager.Load().coins + " xu";
    }

    public void OpenShop()
    {
        home.SetActive(false);
        shop.SetActive(true);
    }

    public void OpenRecords()
    {
        SaveData data = SaveManager.Load();
        stats.text = $"Điểm cao nhất     {data.bestScore}\nCấp cao nhất     {data.bestLevel}\nBoss đã hạ     {data.totalBossesDefeated}\nSố lần chiến thắng     {data.totalVictories}";
        home.SetActive(false);
        records.SetActive(true);
    }

    public void OpenSettings()
    {
        home.SetActive(false);
        settings.SetActive(true);
    }

    public void Play()
    {
        if (loading) return;
        loading = true;
        SceneManager.LoadScene("Gameplay");
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
