using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BossHUD : MonoBehaviour
{
    [SerializeField] GameManager game;
    [SerializeField] BossHealth boss;
    [SerializeField] ManaManager mana;
    [SerializeField] GameObject season;
    [SerializeField] GameObject bossBar;
    [SerializeField] GameObject warning;
    [SerializeField] GameObject manaBar;
    [SerializeField] Image hpFill;
    [SerializeField] Image manaFill;
    [SerializeField] TMP_Text hpText;
    [SerializeField] TMP_Text manaText;
    [SerializeField] TMP_Text hint;

    [SerializeField] BossController attacks;
    [SerializeField] TMP_Text bossName;
    [SerializeField] TMP_Text notice;
    [SerializeField] TMP_Text rootTitle;

    BossPhase lastPhase;
    bool hasTitle;

    void UpdateTitle()
    {
        if (hasTitle && lastPhase == attacks.Phase) return;
        hasTitle = true;
        lastPhase = attacks.Phase;
        string phase = "Bình tĩnh";
        if (attacks.Phase == BossPhase.Angry) phase = "Tức giận";
        if (attacks.Phase == BossPhase.Enraged) phase = "Cuồng nộ";
        bossName.text = boss.data.title + "  /  " + phase;
        rootTitle.text = boss.data.rootName + "  -  Rời khỏi vùng đỏ!";
    }

    void ShowAttack()
    {
        UpdateTitle();
        if (boss.Shielded)
            notice.SetText("Khiên   {0}/3     Hứng táo ánh sáng!", boss.LightPoints);
        else
            notice.text = attacks.Notice;

        notice.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(notice.text));
    }

    void LateUpdate()
    {
        bool intro = game.Phase == RunPhase.BossIntro;
        bool fighting = game.Phase == RunPhase.BossFight;
        season.SetActive(game.Phase == RunPhase.Harvest);
        bossBar.SetActive(intro || fighting);
        warning.SetActive(intro);
        manaBar.SetActive(fighting);
        if (!intro && !fighting)
        {
            hasTitle = false;
            notice.transform.parent.gameObject.SetActive(false);
            return;
        }

        ShowAttack();

        hpFill.fillAmount = (float)boss.HP / boss.MaxHP;
        manaFill.fillAmount = (float)mana.Mana / mana.MaxMana;
        hpText.SetText("{0} / {1}", (float)boss.HP, boss.MaxHP);
        manaText.SetText("Mana   {0} / {1}", (float)mana.Mana, mana.MaxMana);
        if (boss.Shielded) hint.text = boss.Blocked ? "Đạn bị chặn!" : "R bị khóa bởi khiên";
        else if (mana.Remaining > 0) hint.SetText("R hồi {0:1}s", mana.Remaining);
        else if (mana.Ready) hint.text = "Nhấn R để bắn";
        else hint.SetText("R cần {0} mana", mana.Cost);
        hint.color = mana.Ready ? Color.yellow : Color.white;
    }
}
