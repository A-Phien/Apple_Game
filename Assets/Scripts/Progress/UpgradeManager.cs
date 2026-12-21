using System.Collections.Generic;
using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    [SerializeField] UpgradeData[] cards;
    [SerializeField] PlayerController player;

    [SerializeField] PlayerHealth health;
    [SerializeField] bool bossShieldAvailable;

    [SerializeField] SpriteRenderer character;
    [SerializeField] Sprite springSkin, winterSkin;
    SaveData gear;

    public void ApplyEquipment()
    {
        gear = SaveManager.Load();
        if (gear.equippedCharacter == "strong") health.IncreaseMaxHP();

        // Trang phục chỉ đổi hình, giữ nguyên vùng va chạm.
        if (gear.equippedSkin == "spring") character.sprite = springSkin;
        if (gear.equippedSkin == "winter") character.sprite = winterSkin;
        player.ApplyUpgrades(this);
    }

    public int LightPower => 1 + Bonus(Stat.LightPower);

    // Hạng chỉ tồn tại trong ván hiện tại. Không ghi vào file thẻ.
    readonly Dictionary<UpgradeId, int> ranks = new Dictionary<UpgradeId, int>();
    public readonly List<UpgradeData> choices = new List<UpgradeData>();

    public int Rank(UpgradeData card)
    {
        return ranks.TryGetValue(card.id, out int rank) ? rank : 0;
    }

    public int Percent(Stat stat)
    {
        int total = 0;
        foreach (UpgradeData card in cards)
            if (card.stat == stat) total += Rank(card) * card.percent;
        // Cộng thưởng trang bị và thẻ trên cùng chỉ số gốc.
        if (stat == Stat.MoveSpeed && gear.equippedCharacter == "fast") total += 10;
        if (stat == Stat.BasketWidth && gear.equippedBasket == "wide") total += 10;
        if (stat == Stat.Mana && gear.equippedBasket == "magic") total += 10;
        return 100 + total;
    }

    // Cộng số cố định như giây, HP hoặc mana.
    public int Bonus(Stat stat)
    {
        int total = 0;
        foreach (UpgradeData card in cards)
            if (card.stat == stat) total += Rank(card) * card.amount;
        return total;
    }

    public void Draw()
    {
        choices.Clear();
        var common = new List<UpgradeData>();
        var rare = new List<UpgradeData>();
        var epic = new List<UpgradeData>();

        foreach (UpgradeData card in cards)
        {
            if (Rank(card) >= card.maxRank) continue;
            if (card.stat == Stat.LightPower && !bossShieldAvailable) continue;
            if (card.stat == Stat.Heal && health.HP == health.MaxHP) continue;
            if (card.stat == Stat.MaxHP && health.MaxHP >= 5) continue;
            if (card.rarity == Rarity.Common) common.Add(card);
            else if (card.rarity == Rarity.Rare) rare.Add(card);
            else epic.Add(card);
        }

        // Bốc nhóm trước rồi bốc một thẻ trong nhóm. Bỏ nhóm đã hết.
        while (choices.Count < 3)
        {
            int c = common.Count > 0 ? 70 : 0;
            int r = rare.Count > 0 ? 25 : 0;
            int e = epic.Count > 0 ? 5 : 0;
            if (c + r + e == 0) break;

            int roll = Random.Range(0, c + r + e);
            var group = common;
            if (roll >= c + r) group = epic;
            else if (roll >= c) group = rare;

            int index = Random.Range(0, group.Count);
            choices.Add(group[index]);
            group.RemoveAt(index);
        }
    }

    public void Apply(int index)
    {
        UpgradeData card = choices[index];
        ranks[card.id] = Rank(card) + 1;
        choices.Clear();
        if (card.stat == Stat.Heal) health.Heal();
        if (card.stat == Stat.MaxHP) health.IncreaseMaxHP();
        if (card.stat == Stat.Shield) health.GiveShield();
        player.ApplyUpgrades(this);
    }
}
