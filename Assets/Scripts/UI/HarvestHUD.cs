using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HarvestHUD : MonoBehaviour
{
    [SerializeField] GameManager game;
    [SerializeField] PlayerHealth health;
    [SerializeField] PlayerController player;
    [SerializeField] HarvestScore harvest;

    [Header("Level")]
    [SerializeField] XPManager xp;
    [SerializeField] TMP_Text level;
    [SerializeField] Image xpFill;

    [Header("HUD")]
    [SerializeField] Image[] hearts;
    [SerializeField] GameObject shield;
    [SerializeField] TMP_Text score;
    [SerializeField] TMP_Text combo;
    [SerializeField] TMP_Text timer;
    [SerializeField] TMP_Text dash;

    [Header("Panels")]
    [SerializeField] GameObject pausePanel;
    [SerializeField] GameObject confirmPanel;
    [SerializeField] GameObject resultPanel;
    [SerializeField] TMP_Text resultTitle;
    [SerializeField] TMP_Text resultScore;

    [SerializeField] GameObject settingsPanel;
    [SerializeField] TMP_Text confirmTitle, confirmDetails, confirmButton;
    [SerializeField] TMP_Text resultReward;
    bool goingHome;

    int lastSecond = -1;

    void LateUpdate()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            hearts[i].gameObject.SetActive(i < health.MaxHP);
            hearts[i].color = i < health.HP ? Color.white : Color.gray;
        }
        shield.SetActive(health.HasShield);

        level.SetText("Cấp {0}      {1} / {2} XP", xp.Level, xp.XP, xp.RequiredXP);
        xpFill.fillAmount = (float)xp.XP / xp.RequiredXP;
        score.SetText("{0}", harvest.Score);
        combo.SetText("COMBO  {0}", harvest.Combo);

        // Chỉ đổi chuỗi thời gian khi sang giây mới.
        int seconds = Mathf.CeilToInt(game.TimeLeft);
        if (seconds != lastSecond)
        {
            lastSecond = seconds;
            timer.text = $"{seconds / 60:00}:{seconds % 60:00}";
            timer.color = seconds <= 10 ? new Color(1f, .55f, .4f) : Color.white;
        }

        if (player.DashRemaining > 0)
            dash.SetText("Lướt   {0:1}s", player.DashRemaining);
        else
            dash.text = "Lướt";
    }

    public void ShowPause(bool visible)
    {
        pausePanel.SetActive(visible);
        confirmPanel.SetActive(false);
        settingsPanel.SetActive(false);
    }

    public void OpenSettings()
    {
        pausePanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public bool CloseSubmenu()
    {
        if (pausePanel.activeSelf) return false;
        ShowPause(true);
        return true;
    }

    public void ConfirmHome()
    {
        ConfirmRestart();
        goingHome = true;
        confirmTitle.text = "Về menu chính?";
        confirmDetails.text = "Mất tiến độ ván này và không nhận xu.";
        confirmButton.text = "Về menu";
    }

    public void ConfirmAction()
    {
        if (goingHome) game.Home();
        else game.Restart();
    }

    public void ConfirmRestart()
    {
        goingHome = false;
        confirmTitle.text = "Chơi lại từ đầu?";
        confirmDetails.text = "Bạn sẽ mất tiến độ ván này.";
        confirmButton.text = "Chơi lại";
        pausePanel.SetActive(false);
        confirmPanel.SetActive(true);
    }

    public void CancelRestart()
    {
        ShowPause(true);
    }

    public void ShowResult(bool survived, int bosses, bool saved)
    {
        ShowPause(false);
        resultTitle.text = survived ? "Thắng cả bốn mùa!" : "Hết máu!";
        resultScore.text = $"Điểm {harvest.Score}     Cấp {xp.Level}";
        int coins = SaveManager.Reward(harvest.Score, bosses, survived);
        resultReward.text = $"Boss đã hạ  {bosses}/4     Kỷ lục  {SaveManager.Load().bestScore}\n+{coins} xu";
        if (!saved) resultReward.text = $"Boss đã hạ  {bosses}/4     Không lưu được thưởng!";
        resultPanel.SetActive(true);
    }
}
