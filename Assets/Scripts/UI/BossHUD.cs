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

    void LateUpdate()
    {
        bool intro = game.Phase == RunPhase.BossIntro;
        bool fighting = game.Phase == RunPhase.BossFight;
        season.SetActive(game.Phase == RunPhase.Harvest);
        bossBar.SetActive(intro || fighting);
        warning.SetActive(intro);
        manaBar.SetActive(fighting);
        if (!intro && !fighting) return;

        hpFill.fillAmount = (float)boss.HP / boss.MaxHP;
        manaFill.fillAmount = (float)mana.Mana / mana.MaxMana;
        hpText.SetText("{0} / {1}", (float)boss.HP, boss.MaxHP);
        manaText.SetText("Mana   {0} / {1}", (float)mana.Mana, mana.MaxMana);
        if (mana.Remaining > 0) hint.SetText("R hồi {0:1}s", mana.Remaining);
        else if (mana.Ready) hint.text = "Nhấn R để bắn";
        else hint.SetText("R cần {0} mana", mana.Cost);
        hint.color = mana.Ready ? Color.yellow : Color.white;
    }
}
