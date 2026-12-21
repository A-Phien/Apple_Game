using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SaveData
{
    public int schemaVersion = 1;
    public int coins, bestScore, bestLevel;
    public int totalBossesDefeated, totalVictories;
    public string lastCommittedRunId;

    public List<string> unlockedIds = new List<string>();
    public string equippedCharacter = "farmer";
    public string equippedBasket = "bamboo";
    public string equippedSkin = "classic";

    public float musicVolume = .5f;
    public float sfxVolume = .7f;
    public bool fullscreen = true;

    public bool Equipped(string id)
    {
        return id == equippedCharacter || id == equippedBasket || id == equippedSkin;
    }

    public void Validate()
    {
        coins = Mathf.Max(0, coins);
        bestScore = Mathf.Max(0, bestScore);
        bestLevel = Mathf.Max(0, bestLevel);
        totalBossesDefeated = Mathf.Max(0, totalBossesDefeated);
        totalVictories = Mathf.Max(0, totalVictories);
        musicVolume = Mathf.Clamp01(musicVolume);
        sfxVolume = Mathf.Clamp01(sfxVolume);

        // Luôn có bộ mặc định, kể cả khi thiếu dữ liệu trang bị.
        if (unlockedIds == null) unlockedIds = new List<string>();
        foreach (string id in new[] { "farmer", "bamboo", "classic" })
            if (!unlockedIds.Contains(id)) unlockedIds.Add(id);

        equippedCharacter = CheckSlot(equippedCharacter, "farmer", "fast", "strong");
        equippedBasket = CheckSlot(equippedBasket, "bamboo", "wide", "magic");
        equippedSkin = CheckSlot(equippedSkin, "classic", "spring", "winter");
    }

    string CheckSlot(string id, string basic, string first, string second)
    {
        if ((id == first || id == second) && unlockedIds.Contains(id)) return id;
        return basic;
    }
}
