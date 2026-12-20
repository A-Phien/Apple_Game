using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class UpgradePanel : MonoBehaviour
{
    [System.Serializable]
    public class CardView
    {
        public RectTransform button;
        public Image icon;
        public TMP_Text title;
        public TMP_Text rarity;
        public TMP_Text effect;
        public TMP_Text rank;
    }

    public GameManager game;
    public UpgradeManager upgrades;
    public TMP_Text heading;
    public CardView[] views;

    float nextClick;

    public void Show(int level)
    {
        gameObject.SetActive(true);
        heading.text = $"Lên cấp {level}!";
        int count = upgrades.choices.Count;

        for (int i = 0; i < views.Length; i++)
        {
            CardView view = views[i];
            view.button.gameObject.SetActive(i < count);
            if (i >= count) continue;

            // Căn giữa kể cả khi chỉ còn một hoặc hai thẻ.
            float x = (i - (count - 1) / 2f) * 432;
            view.button.anchoredPosition = new Vector2(x, -40);
            UpgradeData card = upgrades.choices[i];
            view.icon.sprite = card.icon;
            view.title.text = card.title;
            view.effect.text = card.effect;
            view.rank.text = $"Hạng {upgrades.Rank(card) + 1} / {card.maxRank}";
            view.rarity.text = "THƯỜNG";
            view.rarity.color = new Color(.09f, .4f, .28f);
            if (card.rarity == Rarity.Rare)
            {
                view.rarity.text = "HIẾM";
                view.rarity.color = new Color(.1f, .34f, .69f);
            }
            if (card.rarity == Rarity.Epic)
            {
                view.rarity.text = "SỬ THI";
                view.rarity.color = new Color(.55f, .2f, .65f);
            }
        }
    }

    void Update()
    {
        Keyboard keys = Keyboard.current;
        if (keys == null) return;
        if (keys.digit1Key.wasPressedThisFrame) Select(0);
        else if (keys.digit2Key.wasPressedThisFrame) Select(1);
        else if (keys.digit3Key.wasPressedThisFrame) Select(2);
    }

    public void Select(int index)
    {
        // Chặn nhấp đúp khi có nhiều lượt liên tiếp, ngay cả lúc game dừng.
        if (index < 0 || index >= upgrades.choices.Count || Time.unscaledTime < nextClick) return;
        nextClick = Time.unscaledTime + .25f;
        game.Choose(index);
    }
}
